using OpenBveApi.Runtime;

namespace Plugin
{
	internal static class SoundManager
	{
		private static SoundHandle[] SoundHandles;
		private static bool[] IsLooped;
		private static double[] LastVolume;
		private static double[] LastPitch;
		private static PlaySoundDelegate PlaySound;

		internal static void Initialise(PlaySoundDelegate playSound, int numIndices)
		{
			SoundHandles = new SoundHandle[numIndices];
			IsLooped = new bool[numIndices];
			LastVolume = new double[numIndices];
			LastPitch = new double[numIndices];
			PlaySound = playSound;
		}

		internal static void Play(int soundIndex, double volume, double pitch, bool loop)
		{
			volume = (volume < 0.0) ? 0.0 : volume;
			pitch = (pitch < 0.0) ? 0.0 : pitch;
			if (SoundHandles[soundIndex] != null)
			{
				if (IsLooped[soundIndex] && SoundHandles[soundIndex].Playing)
				{
					SoundHandles[soundIndex].Volume = volume;
					SoundHandles[soundIndex].Pitch = pitch;
				}
				else if (volume == LastVolume[soundIndex] && pitch == LastPitch[soundIndex])
				{
					SoundHandles[soundIndex].Stop();
					SoundHandles[soundIndex] = PlaySound(soundIndex, volume, pitch, loop);
				}
				else if (SoundHandles[soundIndex].Playing)
				{
					SoundHandles[soundIndex].Pitch = pitch;
					SoundHandles[soundIndex].Volume = volume;
				}
				else
				{
					SoundHandles[soundIndex] = PlaySound(soundIndex, volume, pitch, loop);
				}
			}
			else
			{
				SoundHandles[soundIndex] = PlaySound(soundIndex, volume, pitch, loop);
			}
			IsLooped[soundIndex] = loop;
			LastVolume[soundIndex] = volume;
			LastPitch[soundIndex] = pitch;
		}

		internal static void Stop(int soundIndex)
		{
			if (SoundHandles[soundIndex] != null)
			{
				SoundHandles[soundIndex].Stop();
				IsLooped[soundIndex] = false;
			}
		}

		internal static bool IsPlaying(int soundIndex)
		{
			if (SoundHandles[soundIndex] != null && SoundHandles[soundIndex].Playing)
			{
				return true;
			}
			return false;
		}
	}
}
