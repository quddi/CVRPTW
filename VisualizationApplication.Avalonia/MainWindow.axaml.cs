using System;
using Avalonia.Controls;
using CVRPTW;
using VisualizationApplication.Avalonia.Other;
using VisualizationApplication.Avalonia.Tools;

namespace VisualizationApplication.Avalonia;

public partial class MainWindow : Window, IDisposable
{
    private readonly MainWindowElements _elements;
    private readonly MainWindowReactionHandler _reactionHandler;

    public MainWindow()
    {
        InitializeComponent();

        _elements = new MainWindowElements(
            LoadDataButton, 
            MainPlot, 
            OptimizeButton, 
            VisualizationComboBox, 
            PathCostTextBox, 
            OptimizationMethodComboBox);

        _reactionHandler = new MainWindowReactionHandler(_elements, this);

        _reactionHandler.FileLoaded += FileLoadedHandler;

        ScenarioButton.Click += (_, _) => new ScenarioWindow().Show(this);

        Opened += async (_, _) =>
        {
            if (RoadNetworkLoader.IsOsmFilePresent) await RoadNetworkLoader.LoadAsync(this, download: false);
        };

        Closed += (_, _) => Dispose();
    }

    public void LoadScenarioData(MainData mainData) => _reactionHandler.LoadMainData(mainData, "Сценарій");

    public MainData? CurrentData => _reactionHandler.CurrentData;

    public MainResult? CurrentResult => _reactionHandler.CurrentResult;

    private void FileLoadedHandler(string fileName)
    {
        Title = fileName;
    }

    public void Dispose()
    {
        _reactionHandler.FileLoaded -= FileLoadedHandler;
        _reactionHandler.Dispose();
    }
}