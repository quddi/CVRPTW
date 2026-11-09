using CVRPTW.Computing.Optimizers;

namespace VisualizationApplication.Avalonia.Other;

public static class VisualizationConstants
{
    public static readonly DeterministicAnnealingConfig DeterministicAnnealingConfig = new()
    {
        InitialTemperature = 5000,
        FinalTemperature = 0.5,
        CoolingRate = 0.97,
        MaxIterations = 5000,
        AttemptsPerTemperature = 50,
        CoolingSchedule = CoolingScheduleType.Geometric,
        Verbose = true
    };
}
