using System;
using OpenBveApi.Runtime;

namespace Plugin
{
	internal class LUATO
	{
		internal enum SpeedUnit
		{
			KilometersPerHour,
			MilesPerHour,
			MetersPerSecond
		}

		internal enum StillDoingWhat
		{
			Neutral = 0,
			Accelerate = 1,
			Brake = -1
		}

		internal enum atoDefinedBeaconNumber
		{
			Speed = 101,
			CallingAtStation,
			SignalDistance,
			UseDefaultBrakeIfAvailable
		}

		private enum MechanicsGet
		{
			v,
			u,
			a,
			s
		}

		internal int atoMaxPower;
		internal int atoMaxBrake;
		internal int atoBrake67;
		internal int atoHasHoldBrake;
		internal bool atoDoorClosed;
		internal bool atoSwitched;
		internal bool atoButtonPressed;
		internal bool atoIsRunning;
		internal Time atoStartTime;
		internal int atoStartDelayInMiliseconds;
		internal bool atoFailedEMGStopping;
		internal int atoDriverReverserPos;
		internal int atoDriverPowerPos;
		internal int atoDriverBrakePos;
		internal int atoDefaultPowerNotch;
		internal int atoDefaultBrakeNotch;
		internal long atoProfilePermittedSpeed;
		internal float atoProfileTargetLocation;
		internal double atoNextSignalLocation;
		internal long atoSignalPermittedSpeed;
		internal bool atoActualCallingAtStation;
		internal long atoActualPermittedSpeed;
		internal double atoActualTargetLocation;
		internal double[] atoDecelerationInM_S_S;
		internal int atoLockBrakeNotch;
		internal bool atoUseLockBrakeNotch;
		internal StillDoingWhat atoStillDoingWhat;
		internal SpeedUnit inputUsingSpeedUnit;
		internal Speed _CurrentSpeed = new Speed(0.0);

		internal LUATO()
		{
			atoMaxPower = 0;
			atoMaxBrake = 0;
			atoBrake67 = 0;
			atoHasHoldBrake = 0;
			atoDoorClosed = false;
			atoSwitched = false;
			atoButtonPressed = false;
			atoIsRunning = false;
			atoStartTime = new Time(0.0);
			atoStartDelayInMiliseconds = 1000;
			atoFailedEMGStopping = false;
			atoDriverReverserPos = 0;
			atoDriverPowerPos = 0;
			atoDriverBrakePos = 0;
			atoDefaultPowerNotch = 3;
			atoDefaultBrakeNotch = 1;
			atoProfilePermittedSpeed = 0L;
			atoProfileTargetLocation = -1f;
			atoNextSignalLocation = -1.0;
			atoSignalPermittedSpeed = -1L;
			atoActualCallingAtStation = false;
			atoActualPermittedSpeed = 0L;
			atoActualTargetLocation = -1.0;
			atoLockBrakeNotch = -1;
			atoUseLockBrakeNotch = false;
			atoStillDoingWhat = StillDoingWhat.Neutral;
			inputUsingSpeedUnit = SpeedUnit.MilesPerHour;
		}

		internal void ATOLoad(LoadProperties properties)
		{
			atoDecelerationInM_S_S = new double[6] { 0.0, 0.3333300054073334, 0.666670024394989, 1.0, 1.3333300352096558, 1.6666699647903442 };
		}

		internal void ATOInitialise(InitializationModes mode)
		{
			if (mode == InitializationModes.OffEmergency)
			{
				atoDriverReverserPos = 1;
				atoDriverPowerPos = 0;
				atoDriverBrakePos = atoBrake67;
			}
		}

		internal void ATOSetVehicleSpecs(VehicleSpecs specs)
		{
			atoMaxPower = specs.PowerNotches;
			atoMaxBrake = specs.BrakeNotches;
			atoBrake67 = specs.B67Notch;
			atoHasHoldBrake = Convert.ToInt32(specs.HasHoldBrake);
		}

		internal void ATOKeyDown(VirtualKeys key)
		{
			switch (key)
			{
				case VirtualKeys.S:
					if (!atoIsRunning)
					{
						atoButtonPressed = true;
					}
					break;
				case VirtualKeys.A1:
					if (!atoIsRunning && _CurrentSpeed.KilometersPerHour == 0.0 && atoDriverReverserPos == 1 && atoDriverPowerPos == 0 && atoDriverBrakePos == atoMaxBrake + 1)
					{
						atoSwitched = true;
					}
					break;
				case VirtualKeys.A2:
					if (!atoIsRunning && _CurrentSpeed.KilometersPerHour == 0.0 && atoDriverReverserPos == 1 && atoDriverPowerPos == 0 && atoDriverBrakePos == atoMaxBrake + 1)
					{
						atoSwitched = false;
					}
					break;
			}
		}

		internal void ATOKeyUP(VirtualKeys key)
		{
			if (key == VirtualKeys.S)
			{
				atoButtonPressed = false;
			}
		}

		internal void ATODoor(DoorStates nState)
		{
			if (nState == DoorStates.None)
			{
				atoDoorClosed = true;
			}
			else
			{
				atoDoorClosed = false;
			}
			if (atoActualCallingAtStation)
			{
				atoActualCallingAtStation = false;
			}
		}

		internal void ATOSetReverser(int pos)
		{
			atoDriverReverserPos = pos;
		}

		internal void ATOSetPower(int pos)
		{
			atoDriverPowerPos = pos;
		}

		internal void ATOSetBrake(int pos)
		{
			atoDriverBrakePos = pos;
		}

		internal void ATOBeaconProcessing(BeaconData beacon)
		{
			switch (beacon.Type)
			{
				case (int)atoDefinedBeaconNumber.Speed:
					if (beacon.Optional < 1000 && beacon.Optional >= 0)
					{
						atoProfilePermittedSpeed = Convert.ToInt64(Convert.ToString(beacon.Optional).Substring(0));
						atoProfileTargetLocation = -1f;
					}
					else if (beacon.Optional < 100000000)
					{
						string text = Convert.ToString(beacon.Optional);
						atoProfilePermittedSpeed = Convert.ToInt64(text.Substring(0, text.Length - 6));
						atoProfileTargetLocation = Convert.ToSingle(text.Substring(text.Length - 6));
					}
					ATOWriteActualSpeed();
					ATOSetAccelBrakeCommand();
					ATOWriteActualLocation();
					break;
				case (int)atoDefinedBeaconNumber.CallingAtStation:
					atoActualCallingAtStation = true;
					atoActualPermittedSpeed = 0L;
					atoActualTargetLocation = beacon.Optional;
					atoStillDoingWhat = StillDoingWhat.Brake;
					break;
				case (int)atoDefinedBeaconNumber.UseDefaultBrakeIfAvailable:
					if (beacon.Optional == 1 || beacon.Optional == 0)
					{
						atoUseLockBrakeNotch = Convert.ToBoolean(beacon.Optional);
						atoLockBrakeNotch = -1;
					}
					else if (beacon.Optional >= 100 && beacon.Optional < 1000)
					{
						atoUseLockBrakeNotch = Convert.ToBoolean(Convert.ToInt32(Convert.ToString(beacon.Optional).Substring(0, 1)));
						atoLockBrakeNotch = Convert.ToInt32(Convert.ToString(beacon.Optional).Substring(1));
					}
					break;
				case (int)atoDefinedBeaconNumber.SignalDistance:
					break;
			}
		}

		internal void ATORunning(ElapseData data)
		{
			data.DebugMessage = atoSwitched + "" + atoIsRunning + "[" + atoActualPermittedSpeed + "|" + atoProfilePermittedSpeed + "|" + atoSignalPermittedSpeed + "], [" + atoActualTargetLocation + "|" + atoProfileTargetLocation + "|" + atoNextSignalLocation + "], [" + atoFailedEMGStopping + "], @: ";
			_CurrentSpeed = data.Vehicle.Speed;
			atoDriverReverserPos = data.Handles.Reverser;
			atoDriverPowerPos = data.Handles.PowerNotch;
			atoDriverBrakePos = data.Handles.BrakeNotch;
			if (!atoSwitched)
			{
				return;
			}
			if (atoButtonPressed)
			{
				if (data.Vehicle.Speed.KilometersPerHour == 0.0 && atoDriverReverserPos == 1 && atoDriverPowerPos == 0 && atoDriverBrakePos == atoMaxBrake + 1 && atoDoorClosed)
				{
					if (!atoActualCallingAtStation)
					{
						ATOWriteActualSpeed();
						ATOSetAccelBrakeCommand();
						ATOWriteActualLocation();
					}
					atoStartTime = data.TotalTime;
					data.DebugMessage += "atoIsRunning - >";
					atoIsRunning = true;
				}
				else
				{
					data.DebugMessage += "!atoIsRunning XXX";
					atoIsRunning = false;
					atoButtonPressed = false;
				}
			}
			if (atoFailedEMGStopping && data.Vehicle.Speed.KilometersPerHour == 0.0)
			{
				data.DebugMessage += "HOLD";
				atoIsRunning = false;
			}
			if (atoActualCallingAtStation && data.Vehicle.Speed.KilometersPerHour == 0.0)
			{
				atoIsRunning = false;
			}
			if (atoIsRunning)
			{
				data.DebugMessage += "atoIsRunning -> ";
				atoButtonPressed = false;
				if (atoDriverReverserPos != 1 && atoDriverPowerPos != 0 && atoDriverBrakePos != atoMaxBrake + 1)
				{
					data.DebugMessage += "HandleNotCorrect -> ";
					atoFailedEMGStopping = true;
				}
				if (!atoFailedEMGStopping)
				{
					data.DebugMessage += "!atoFailedEMGStopping -> ";
					data.Handles.Reverser = 1;
					if (inputUsingSpeedUnit == SpeedUnit.KilometersPerHour)
					{
						throw new NotImplementedException();
					}
					if (inputUsingSpeedUnit == SpeedUnit.MilesPerHour)
					{
						if (data.Vehicle.Speed.MilesPerHour < (double)(atoActualPermittedSpeed - 2) || (atoStillDoingWhat == StillDoingWhat.Accelerate && data.Vehicle.Speed.MilesPerHour < (double)(atoActualPermittedSpeed - 1)))
						{
							data.DebugMessage += "Accel";
							if (data.Vehicle.Speed.MilesPerHour == 0.0 && data.TotalTime.Milliseconds < atoStartTime.Milliseconds + (double)atoStartDelayInMiliseconds)
							{
								data.DebugMessage = string.Concat(data.DebugMessage, "(But delayed for ", atoStartDelayInMiliseconds, " mSecs)");
								data.Handles.PowerNotch = 0;
								data.Handles.BrakeNotch = 0;
							}
							else
							{
								data.Handles.PowerNotch = atoDefaultPowerNotch;
								data.Handles.BrakeNotch = 0;
							}
						}
						else if (data.Vehicle.Speed.MilesPerHour > (double)(atoActualPermittedSpeed + 1) || (atoStillDoingWhat == StillDoingWhat.Brake && data.Vehicle.Speed.MilesPerHour > (double)atoActualPermittedSpeed))
						{
							data.DebugMessage += "Brake -> ";
							if (atoActualTargetLocation > -1.0)
							{
								if (data.Vehicle.Speed.MilesPerHour > 2.0)
								{
									int num = 0;
									double num2 = Mechanics(MechanicsGet.a, SpeedConversion(SpeedUnit.MilesPerHour, SpeedUnit.MetersPerSecond, atoActualPermittedSpeed), data.Vehicle.Speed.MetersPerSecond, 0.0, atoActualTargetLocation - data.Vehicle.Location);
									for (int num3 = atoMaxBrake; num3 > -1; num3--)
									{
										if (num2 >= atoDecelerationInM_S_S[num3])
										{
											num = num3;
											break;
										}
									}
									data.DebugMessage = string.Concat(data.DebugMessage, "suggest(", num, ", ", num2, ") ");
									if (atoUseLockBrakeNotch)
									{
										data.DebugMessage += "but locked as (";
										data.Handles.PowerNotch = 0;
										if (atoLockBrakeNotch == -1)
										{
											data.DebugMessage += "default)";
											data.Handles.BrakeNotch = atoDefaultBrakeNotch;
										}
										else
										{
											data.DebugMessage = data.DebugMessage + atoLockBrakeNotch + ")";
											data.Handles.BrakeNotch = atoLockBrakeNotch;
										}
									}
									else
									{
										data.Handles.PowerNotch = 0;
										data.Handles.BrakeNotch = num;
									}
								}
								else
								{
									double num4 = Mechanics(MechanicsGet.s, 0.0, data.Vehicle.Speed.MetersPerSecond, atoDecelerationInM_S_S[atoDefaultBrakeNotch], 0.0);
									if (data.Vehicle.Location + num4 >= atoActualTargetLocation - 0.15)
									{
										data.DebugMessage += "Lwr2(B1)";
										data.Handles.PowerNotch = 0;
										data.Handles.BrakeNotch = atoDefaultBrakeNotch;
									}
									else
									{
										data.DebugMessage += "Lwr2(B0)";
										data.Handles.PowerNotch = 0;
										data.Handles.BrakeNotch = 0;
									}
								}
							}
							else
							{
								data.DebugMessage += "default";
								data.Handles.PowerNotch = 0;
								data.Handles.BrakeNotch = atoDefaultBrakeNotch;
							}
						}
						else
						{
							data.DebugMessage += "Neutl";
							atoStillDoingWhat = StillDoingWhat.Neutral;
							data.Handles.PowerNotch = 0;
							data.Handles.BrakeNotch = 0;
						}
					}
					else if (inputUsingSpeedUnit == SpeedUnit.MetersPerSecond)
					{
						throw new NotImplementedException();
					}
				}
				else
				{
					data.Handles.Reverser = 1;
					data.Handles.PowerNotch = 0;
					data.Handles.BrakeNotch = atoMaxBrake + 1;
				}
			}
			else
			{
				data.Handles.Reverser = 1;
				data.Handles.PowerNotch = 0;
				data.Handles.BrakeNotch = atoMaxBrake;
			}
		}

		internal void ATOSetAccelBrakeCommand()
		{
			if (inputUsingSpeedUnit == SpeedUnit.KilometersPerHour)
			{
				if (_CurrentSpeed.KilometersPerHour < (double)(atoActualPermittedSpeed - 1))
				{
					atoStillDoingWhat = StillDoingWhat.Accelerate;
				}
				else if (_CurrentSpeed.KilometersPerHour > (double)atoActualPermittedSpeed)
				{
					atoStillDoingWhat = StillDoingWhat.Brake;
				}
				else
				{
					atoStillDoingWhat = StillDoingWhat.Neutral;
				}
			}
			else if (inputUsingSpeedUnit == SpeedUnit.MilesPerHour)
			{
				if (_CurrentSpeed.MilesPerHour < (double)(atoActualPermittedSpeed - 1))
				{
					atoStillDoingWhat = StillDoingWhat.Accelerate;
				}
				else if (_CurrentSpeed.MilesPerHour > (double)atoActualPermittedSpeed)
				{
					atoStillDoingWhat = StillDoingWhat.Brake;
				}
				else
				{
					atoStillDoingWhat = StillDoingWhat.Neutral;
				}
			}
			else if (inputUsingSpeedUnit == SpeedUnit.MetersPerSecond)
			{
				if (_CurrentSpeed.MetersPerSecond < (double)(atoActualPermittedSpeed - 1))
				{
					atoStillDoingWhat = StillDoingWhat.Accelerate;
				}
				else if (_CurrentSpeed.MetersPerSecond > (double)atoActualPermittedSpeed)
				{
					atoStillDoingWhat = StillDoingWhat.Brake;
				}
				else
				{
					atoStillDoingWhat = StillDoingWhat.Neutral;
				}
			}
		}

		internal void ATOWriteActualSpeed()
		{
			if (!atoActualCallingAtStation)
			{
				if (atoSignalPermittedSpeed != -1 && atoSignalPermittedSpeed < atoProfilePermittedSpeed)
				{
					atoActualPermittedSpeed = atoSignalPermittedSpeed;
				}
				else
				{
					atoActualPermittedSpeed = atoProfilePermittedSpeed;
				}
			}
		}

		internal void ATOWriteActualLocation()
		{
			if (atoProfileTargetLocation != -1f)
			{
				if (atoNextSignalLocation != -1.0 && atoNextSignalLocation < (double)atoProfileTargetLocation)
				{
					atoActualTargetLocation = atoNextSignalLocation;
				}
				else
				{
					atoActualTargetLocation = atoProfileTargetLocation;
				}
			}
		}

		internal double SpeedConversion(SpeedUnit FromUnit, SpeedUnit ToUnit, double original)
		{
			switch (FromUnit)
			{
				case SpeedUnit.KilometersPerHour:
					switch (ToUnit)
					{
						case SpeedUnit.KilometersPerHour:
							return original;
						case SpeedUnit.MilesPerHour:
							return original / 1.609344;
						case SpeedUnit.MetersPerSecond:
							return original / 3.6;
						default:
							throw new Exception("Invalid value for ToUnit");
					}
				case SpeedUnit.MilesPerHour:
					switch (ToUnit)
					{
						case SpeedUnit.KilometersPerHour:
							return original * 1.609344;
						case SpeedUnit.MilesPerHour:
							return original;
						case SpeedUnit.MetersPerSecond:
							return original * 0.44704;
						default:
							throw new Exception("Invalid value for ToUnit");
					}
				case SpeedUnit.MetersPerSecond:
					switch (ToUnit)
					{
						case SpeedUnit.KilometersPerHour:
							return original * 3.6;
						case SpeedUnit.MilesPerHour:
							return original / 0.44704;
						case SpeedUnit.MetersPerSecond:
							return original;
						default:
							throw new Exception("Invalid value for ToUnit");
					}
				default:
					throw new Exception("Invalid value for FromUnit");
			}
		}

		private double Mechanics(MechanicsGet Get, double v, double u, double a, double s)
		{
			switch (Get)
			{
				case MechanicsGet.v:
					v = Math.Sqrt(2.0 * s * a + u * u);
					return Math.Abs(v);
				case MechanicsGet.u:
					u = Math.Sqrt(-2.0 * s * a + v * v);
					return Math.Abs(u);
				case MechanicsGet.s:
					s = (v * v - u * u) / (2.0 * a);
					return Math.Abs(s);
				case MechanicsGet.a:
					a = (v * v - u * u) / (2.0 * s);
					return Math.Abs(a);
				default:
					throw new Exception("Values rather than constants defined in enumerator \"LUATO.MechanicsGet\" are not accepted.");
			}
		}
	}
}
