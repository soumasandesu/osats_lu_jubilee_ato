using System;
using OpenBveApi.Runtime;

namespace Plugin
{
	internal class Doors
	{
		private bool leftOpenOn;
		private bool rightOpenOn;
		private int leftOpenAtsIndex;
		private int rightOpenAtsIndex;

		internal Doors()
		{
			leftOpenOn = false;
			rightOpenOn = false;
			leftOpenAtsIndex = 54;
			rightOpenAtsIndex = 55;
		}

		internal void DoorsDoorChange(DoorStates newState)
		{
			switch (newState)
			{
				case DoorStates.Left:
					leftOpenOn = true;
					rightOpenOn = false;
					break;
				case DoorStates.Right:
					leftOpenOn = false;
					rightOpenOn = true;
					break;
				default:
					leftOpenOn = false;
					rightOpenOn = false;
					break;
			}
		}

		internal void DoorPanelUpdate(int[] panel)
		{
			panel[leftOpenAtsIndex] = Convert.ToInt32(leftOpenOn);
			panel[rightOpenAtsIndex] = Convert.ToInt32(rightOpenOn);
		}
	}
}
