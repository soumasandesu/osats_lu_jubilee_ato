using System;
using OpenBveApi.Runtime;

namespace Plugin
{
	internal class PowerControl
	{
		private double _position;
		private float[] powerPickupPoints;
		private double gapStartPoint;
		private int gapLength;

		internal PowerControl()
		{
			_position = 0.0;
			powerPickupPoints = new float[4] { 10f, 11f, 12f, 14f };
			gapStartPoint = 0.0;
			gapLength = 0;
		}

		internal void PowerControlBeacon(BeaconData beacon)
		{
			if (beacon.Type == 20)
			{
				gapStartPoint = _position;
				gapLength = beacon.Optional;
			}
		}

		internal void PowerControlElapse(ElapseData data)
		{
			_position = data.Vehicle.Location;
			if (data.Vehicle.Location >= gapStartPoint + (double)powerPickupPoints[0]
				&& data.Vehicle.Location <= gapStartPoint + (double)gapLength + (double)powerPickupPoints[powerPickupPoints.Length - 1])
			{
				data.Handles.Reverser = 0;
				data.Handles.PowerNotch = 0;
			}
		}
	}
}
