using System;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using OpenTabletDriver.Plugin;

namespace Saturn; 

public class MultifilterConfig 
{
    public bool HoverSettingsEnabled { get; set; } = false;
    public double ReverseEmaHover { get; set; } = 1.0;
    public double StockEmaWeightHover { get; set; } = 1.0;
    public double InnerRadiusHover { get; set; } = 0.0;
    public double DistanceSmoothingHover { get; set; } = 0.0;
    public double SepMultHover { get; set; } = 1.0;
    public double AccelResponseHover { get; set; } = 0.0;
    public double AreaScaleHover { get; set; } = 1.0;
    public double XModifierHover { get; set; } = 1.0;
    public double PredictionRatioHover { get; set; } = 0.0;

    public bool ForceModDetection { get; set; } = false;
    public double SeparationWeightScaleMult { get; set; } = 1.0;
    public double DeadzoneDirectionLerpMult { get; set; } = 1.0;

    public double TimeScale { get; set; } = 1.0;
    public double DistanceSmoothingTimeScale { get; set; } = 1.0;
    public double AccelResponseTimeScale { get; set; } = 1.0;
    public double DistanceSmoothingPower { get; set; } = 2.0;
    public double AccelResponsePower { get; set; } = 3.0;
    public double AccelResponseBaseInnerDistanceThreshold { get; set; } = 250.0;
    public double AccelResponseBaseOuterDistanceThreshold { get; set; } = 1000.0;
    public double InnerRadiusRecoveryLimit { get; set; } = 1.0;
    public bool UseDirectionForClamping { get; set; } = true;

    public bool DisableTabletTweaks { get; set; } = false;
    public bool VecMatMul { get; set; } = false;

    public int MovementScalingWindow { get; set; } = 1;
    public int HRRAccelResponseScalingWindow { get; set; } = 4;

    public uint ScaleStockEmaWeightByMovement { get; set; } = 0;                   
    public uint ScaleInnerRadiusByMovement { get; set; } = 0;
    public uint ScaleDistanceSmoothingByMovement { get; set; } = 0;
    public uint ScaleSepMultByMovement { get; set; } = 0;
    public uint ScaleAccelResponseByMovement { get; set; } = 0;
    public uint ScaleAreaScaleByMovement { get; set; } = 0;
    public uint ScaleXModifierByMovement { get; set; } = 0;
    public uint ScalePredictionRatioByMovement { get; set; } = 0;
    public uint ScaleTimeScaleByMovement { get; set; } = 0;
    public uint ScaleDistanceSmoothingTimeScaleByMovement { get; set; } = 0;
    public uint ScaleAccelResponseTimeScaleByMovement { get; set; } = 0;

    public double StartVelocityThreshold { get; set; } = 0.0;
    public double StartAccelThreshold { get; set; } = 0.0;
    public double StartJerkThreshold { get; set; } = 0.0;
    public double StartAbsAThreshold { get; set; } = 0.0;
    public double StartAAbsJThreshold { get; set; } = 0.0;
    public double StartAbsAAbsJThreshold { get; set; } = 0.0;
    public double StartAbsJThreshold { get; set; } = 0.0;

    public double EndVelocityThreshold { get; set; } = 0.0;
    public double EndAccelThreshold { get; set; } = 0.0;
    public double EndJerkThreshold { get; set; } = 0.0;
    public double EndAbsAThreshold { get; set; } = 0.0;
    public double EndAAbsJThreshold { get; set; } = 0.0;
    public double EndAbsAAbsJThreshold { get; set; } = 0.0;
    public double EndAbsJThreshold { get; set; } = 0.0;

    public double StartStockEmaWeightMult { get; set; } = 1.0;
    public double StartInnerRadiusMult { get; set; } = 1.0;
    public double StartDistanceSmoothingMult { get; set; } = 1.0;
    public double StartSepMultMult { get; set; } = 1.0;
    public double StartAccelResponseMult { get; set; } = 1.0;
    public double StartAreaScaleMult { get; set; } = 1.0;
    public double StartXModifierMult { get; set; } = 1.0;
    public double StartPredictionRatioMult { get; set; } = 1.0;
    public double StartTimeScaleMult { get; set; } = 1.0;
    public double StartDistanceSmoothingTimeScaleMult { get; set; } = 1.0;
    public double StartAccelResponseTimeScaleMult { get; set; } = 1.0;

    public double EndStockEmaWeightMult { get; set; } = 1.0;
    public double EndInnerRadiusMult { get; set; } = 1.0;
    public double EndDistanceSmoothingMult { get; set; } = 1.0;
    public double EndSepMultMult { get; set; } = 1.0;
    public double EndAccelResponseMult { get; set; } = 1.0;
    public double EndAreaScaleMult { get; set; } = 1.0;
    public double EndXModifierMult { get; set; } = 1.0;
    public double EndPredictionRatioMult { get; set; } = 1.0;
    public double EndTimeScaleMult { get; set; } = 1.0;
    public double EndDistanceSmoothingTimeScaleMult { get; set; } = 1.0;
    public double EndAccelResponseTimeScaleMult { get; set; } = 1.0;

    public bool Enabled { get; private set; } = false;
    public static bool vmm { get; private set; } = false;

    public void Enable() {
        this.Enabled = true;
        ReverseEmaHover = Math.Clamp(ReverseEmaHover, 0.0, 1.0);
        StockEmaWeightHover = Math.Clamp(StockEmaWeightHover, 0.001, 1.0);
        InnerRadiusHover = Math.Max(InnerRadiusHover, 0.0);
        DistanceSmoothingHover = Math.Max(DistanceSmoothingHover, 0.0);
        SepMultHover = Math.Max(SepMultHover, 0.5);
        AccelResponseHover = Math.Max(AccelResponseHover, 0.0);
        XModifierHover = Math.Clamp(XModifierHover, 0.01, 100.0);
        PredictionRatioHover = Math.Clamp(PredictionRatioHover, 0.0, 1.0);
        SeparationWeightScaleMult = Math.Clamp(SeparationWeightScaleMult, 0.0, 1.0);
        DeadzoneDirectionLerpMult = Math.Clamp(DeadzoneDirectionLerpMult, 0.0, 1.0);
        DistanceSmoothingPower = Math.Max(DistanceSmoothingPower, 0.0);
        AccelResponsePower = Math.Max(AccelResponsePower, 0.0);
        AccelResponseBaseInnerDistanceThreshold = Math.Max(AccelResponseBaseInnerDistanceThreshold,
        0.0);
        
        AccelResponseBaseOuterDistanceThreshold = Math.Max(AccelResponseBaseOuterDistanceThreshold,
        AccelResponseBaseInnerDistanceThreshold);
        
        TimeScale = Math.Max(TimeScale, 0.0);
        DistanceSmoothingTimeScale = Math.Max(DistanceSmoothingTimeScale, 0.0);
        AccelResponseTimeScale = Math.Max(AccelResponseTimeScale, 0.0);
        InnerRadiusRecoveryLimit = Math.Clamp(InnerRadiusRecoveryLimit, 0.0, 1.0);
        MovementScalingWindow = Math.Clamp(MovementScalingWindow, 1, 32);
        HRRAccelResponseScalingWindow = Math.Clamp(HRRAccelResponseScalingWindow, 1, 32);

        if (VecMatMul) {
            vmm = true;
        }
    }
}

public class MultifilterConfigParser 
{
    public static void ReadConfig(ref MultifilterConfig config, string name) 
    {
        
        int res = 0;
        string exPath = Path.Combine(AppContext.BaseDirectory, "SaturnConfig", name + ".json");
        if (File.Exists(exPath)) {
            try {
                string json = File.ReadAllText(exPath);
                var loaded = JsonSerializer.Deserialize<MultifilterConfig>(json);
                if (loaded != null) {
                    config = loaded;
                    config.Enable();
                }
                else {
                    res = 3;
                }
            }
            catch {
                res = 2;
            }
        } 
        else 
            res = 1;

        if (res != 0) {
            config = new MultifilterConfig();
            Log.Write("Multifilter", "Config file could not be read. Resetting to defaults.", LogLevel.Warning, false, false);
        }
        else {
            Log.Write("Multifilter", "Config file read successfully.", LogLevel.Info, false, false);
        }   
    }
}


