using System;
using OpenTabletDriver.Plugin;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Output;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Timing;
using OpenTabletDriver.Plugin.DependencyInjection;
using static Saturn.Utils;

namespace Saturn
{
    [PluginName("Saturn - Post-Processing")]
    public class PostProcessing : OutputModeAware
    {
        public PostProcessing() : base()
        {        
        }

        [Property("Lock Mode"), DefaultPropertyValue("Distance - Radial"), PropertyValidated(nameof(lockModes)), ToolTip
        (
            "Decides behavior of locked position.\n" +
            "Radial is similar to Radial Follow, Instant is similar to Chatter Exterminator.\n" +
            "Distance works off comparing points, while Axis separates the axes."
        )]
        public string lockMode { get; set; } = "Distance";
        public static IEnumerable<string> lockModes { get; set; } = new List<string> { "Distance - Radial", "Axis - Radial", "Distance - Instant", "Axis - Instant"};
    
        [Property("Lock Threshold"), DefaultPropertyValue(0.0), Unit("px")]
        public double lockThreshold { 
            set => _lockThreshold = Math.Max(0.0, value);
            get => _lockThreshold;
        }
        public double _lockThreshold = 0.0;

        [BooleanProperty("Lock Compensation", ""), DefaultPropertyValue(false), ToolTip
        (
            "Attempts to compensate for the area change that is brought on by locking.\n" +
            "On the radial settings, the area is usually effectively shrunk at the borders by the threshold value.\n" +
            "This multiplies input so that on that setting the input's range is brought back. Extends area on the instant settings."
        )]
        public bool compensation { set; get; } = false;

        [Property("Position Rounding"), DefaultPropertyValue(0.0), Unit("px"), ToolTip(
            "Rounds the position to the nearest value set."
        )]
        public double rounding { 
            set => _rounding = Math.Max(0.0, value);
            get => _rounding;
        }
        public double _rounding = 0.0;

        [Property("Forced Pressure Send Chatter"), DefaultPropertyValue(0.0), Unit("px"), ToolTip(
            "In some cases, a drawing application will not detect increased pressure unless the cursor has moved some amount.\n" +
            "If this is above 0, then the position will move the setting's amount away from the rounded position\n" +
            "when the pressure changes."
        )]
        public double chatter { 
            set => _chatter = Math.Max(0.0, value);
            get => _chatter;
        }
        public double _chatter = 0.0;

        [Property("Final Position EMA Weight"), DefaultPropertyValue(1.0), ToolTip(
            ""
        )]
        public double finalPosWeight { 
            set => _finalPosWeight = Math.Max(0.0, value);
            get => _finalPosWeight;
        }
        public double _finalPosWeight = 1.0;

        [Property("Final Pressure EMA Weight"), DefaultPropertyValue(1.0), ToolTip(
            ""
        )]
        public double finalPressureWeight { 
            set => _finalPressureWeight = Math.Max(0.0, value);
            get => _finalPressureWeight;
        }
        public double _finalPressureWeight = 1.0;

        public override PipelinePosition Position => PipelinePosition.PostTransform;

        public override event Action<IDeviceReport>? Emit;

        public override void Consume(IDeviceReport value) 
        {
            if (value is ITabletReport report) {
                outputMode = GetOutputMode();
                if (outputMode.Type == OutputType.absolute) {
                    currPosition = new Double2(report.Position);
                    displayCenter = new Double2(GetDisplayCenter());
                    displayArea = new Double2(GetDisplayArea());
                    relativeCenter = displayArea * 0.5;
                    minPoint = displayCenter - (relativeCenter);
                    maxPoint = displayCenter + (relativeCenter);
                    if (lockThreshold != 0.0) {
                        switch (lockCode) {
                            case 1:
                                Double2 diff = (currPosition - lockPosition);
                                Double2 dir = (currPosition - lastPosition);
                                double length = diff.Length() - lockThreshold;
                                if (length > 0) {
                                    if (Double2.DotOfNormalized(dir, diff) > 0) {
                                        lockPosition += (length * dir.Normalize());
                                    }

                                    Double2 newdiff = (currPosition - lockPosition);
                                    double scale = Smoothstep(newdiff.Length(), lockThreshold * 1.5, lockThreshold * 3.0);
                                    lockPosition = Double2.Lerp(lockPosition, currPosition - lockThreshold * (newdiff.Normalize()), scale);
                                }

                                if (Math.Abs(currPosition.X - displayCenter.X) == (relativeCenter.X) && Math.Abs(lockPosition.X - displayCenter.X) < (relativeCenter.X - lockThreshold) && dir.X == 0) {
                                    if (currPosition.X >= displayCenter.X) lockPosition.X = maxPoint.X - lockThreshold;
                                    else lockPosition.X = minPoint.X + lockThreshold;   
                                }

                                if (Math.Abs(currPosition.Y - displayCenter.Y) == (relativeCenter.Y) && Math.Abs(lockPosition.Y - displayCenter.Y) < (relativeCenter.Y - lockThreshold) && dir.Y == 0) {
                                    if (currPosition.Y >= displayCenter.Y) lockPosition.Y = maxPoint.Y - lockThreshold;
                                    else lockPosition.Y = minPoint.Y + lockThreshold;    
                                }
                            break;
                            case 2:
                                double dx = currPosition.X - lockPosition.X;
                                double dy = currPosition.Y - lockPosition.Y;
                                lockPosition.X += double.Sign(dx) * Math.Max(Math.Abs(dx) - lockThreshold, 0);
                                lockPosition.Y += double.Sign(dy) * Math.Max(Math.Abs(dy) - lockThreshold, 0);
                            break;
                            case 3:
                                if (Double2.Distance(currPosition, lockPosition) > lockThreshold) 
                                    lockPosition = currPosition;    
                            break;
                            case 4:
                                if (Math.Abs(currPosition.X - lockPosition.X) > lockThreshold)
                                    lockPosition.X = currPosition.X;
                                if (Math.Abs(currPosition.Y - lockPosition.Y) > lockThreshold)
                                    lockPosition.Y = currPosition.Y;
                            break;
                            default:
                            break;
                        }
                    }
                    else lockPosition = currPosition;

                    if (compensation) {
                        compPosition = lockPosition - displayCenter;
                        compPosition.X *= (displayCenter.X) / (displayCenter.X - lockThreshold);
                        compPosition.Y *= (displayCenter.Y) / (displayCenter.Y - lockThreshold);
                        compPosition += displayCenter;
                    }
                    else compPosition = lockPosition;

                    if (rounding != 0.0) {
                        roundedPosition = Double2.Round(compPosition / rounding, 1) * rounding;
                    }
                    else roundedPosition = compPosition;

                    if (chatter != 0.0) {
                        if (report.Pressure != savedPressure) {
                            savedPressure = report.Pressure;
                            oscTick *= -1.01;
                            oscTick += double.Sign(oscTick) * 0.5 * Math.PI;
                            Double2 yer = Double2.Rotate(new Double2(chatter, 0), oscTick);
                            yer.X *= 0.5;
                            yer = chatter * yer.Normalize();
                            chatteredPosition = roundedPosition + yer;
                            if (Math.Abs(oscTick) > 25.0) 
                                oscTick *= 0.1; 
                        }
                        else chatteredPosition = roundedPosition;
                    }
                    else chatteredPosition = roundedPosition;

                    if (finalPosWeight != 1.0) {
                        if (outputPosition == new Double2(-1, -1))
                            outputPosition = chatteredPosition;
                        outputPosition = Double2.Lerp(outputPosition, chatteredPosition, finalPosWeight);
                    }
                    else outputPosition = chatteredPosition;

                    if (finalPressureWeight != 1.0) {
                        outputPressure = double.Lerp(outputPressure, (double)report.Pressure, finalPressureWeight);
                    }
                    else outputPressure = report.Pressure;

                    outputPosition = Double2.Clamp(outputPosition, minPoint, maxPoint);

                    lastPosition = currPosition;

                    report.Position = outputPosition.AsVector2();
                    report.Pressure = (uint)outputPressure;
                }
            }
            Emit.Invoke(value);
        }

        Double2 currPosition, lastPosition, lockPosition;
        Double2 compPosition, roundedPosition, chatteredPosition;
        Double2 outputPosition = new Double2(-1, -1);
        int lockCode = 1;
        double oscTick = 1.0;
        uint savedPressure;
        double outputPressure;
        Double2 displayCenter, displayArea, relativeCenter;
        Double2 minPoint, maxPoint;
        OutputMode outputMode;

        [OnDependencyLoad]
        public void Initialize()
        {
            lockCode = lockMode switch {
                "Axis - Radial" => 2,
                "Distance - Instant" => 3,
                "Axis - Instant" => 4,
                _ => 1
            };
        }
    }
}