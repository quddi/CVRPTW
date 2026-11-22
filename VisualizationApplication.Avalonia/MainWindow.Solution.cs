using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Interactivity;
using CVRPTW;
using CVRPTW.Computing;
using CVRPTW.Computing.Estimators;
using CVRPTW.Computing.Estimators.Time;
using CVRPTW.Computing.Optimizers;
using DistanceMatrixComputing.Roads;
using VisualizationApplication.Avalonia.Map;
using VisualizationApplication.Avalonia.Other;
using VisualizationApplication.Avalonia.Tools;

namespace VisualizationApplication.Avalonia;

public partial class MainWindow
{
    private const int AllCarsIndex = 0;
    private const int GpuMatrixMethodIndex = 1;

    private readonly Dictionary<int, ScottPlot.Color> _carColors = new();
    private MainData? _mainData;
    private MainResult? _mainResult;
    private IMainResultEstimator? _estimator;
    private MainResultOptimizer[]? _optimizers;
    private List<CarRoute> _routes = [];
    private int _unreachablePairs;
    private bool _suspendResultView;
    private GpuRoadMatrixCalculator? _gpuCalculator;
    private RoadSpatialIndex? _gpuSnapIndex;

    private record CarRoute(CarResult Result, MapRoute? Route, double Meters, int MissingLegs);

    private async void CalculateButtonClickHandler(object? sender, RoutedEventArgs e)
    {
        if (RoadNetworkLoader.CurrentLineGraph is not { } lineGraph || RoadNetworkLoader.CurrentSnapIndex is not { } snapIndex)
        {
            await MessageBox.Show(this, "Спершу завантажте OSM.");
            return;
        }

        if (!TryReadScenario(out var scenario, out var error))
        {
            await MessageBox.Show(this, error);
            return;
        }

        var useGpu = MatrixMethodComboBox.SelectedIndex == GpuMatrixMethodIndex;

        var result = await VisualizationExtensions.StartAsProgress(this, "Розрахунок дорожньої матриці...", _ =>
        {
            try
            {
                IRoadMatrixCalculator calculator = useGpu ? GetGpuCalculator(lineGraph, snapIndex) : new RoadMatrixCalculator(lineGraph, snapIndex);
                var stopwatch = Stopwatch.StartNew();
                var data = ScenarioMainDataBuilder.Build(scenario, calculator);
                var method = calculator is GpuRoadMatrixCalculator gpu ? $"GPU ({gpu.DeviceName})" : "CPU";

                return (Data: (MainData?)data, Error: (string?)null, Info: $"Матриця: {method}, {stopwatch.Elapsed.TotalSeconds:F2} с.");
            }
            catch (ArgumentException exception)
            {
                return (Data: null, Error: exception.Message, Info: "");
            }
            catch (Exception exception) when (useGpu)
            {
                return (Data: null, Error: $"GPU недоступний: {exception.Message}", Info: "");
            }
        });

        if (result.Data == null)
        {
            if (result.Error != null) await MessageBox.Show(this, "Розрахунок неможливий:\n" + result.Error);
            return;
        }

        _mainData = result.Data;
        _unreachablePairs = _mainData.Distances!.CountUnreachable(Constants.DefaultMatrixId);

        SetUpSolvers(_mainData);
        _mainResult = new DistanceMainComputer(_mainData, _estimator!).Compute();

        FillOptimizerComboBox();
        OptimizeButton.IsEnabled = true;
        MainTabs.SelectedIndex = ResultTabIndex;
        StatusTextBlock.Text = $"Початковий розв'язок побудовано. {result.Info}";

        await ShowRoutesAsync();
    }

    private async void OptimizeButtonClickHandler(object? sender, RoutedEventArgs e)
    {
        if (_optimizers == null || _mainResult == null || _mainData == null) return;

        if (OptimizationMethodComboBox.SelectedIndex < 0)
        {
            await MessageBox.Show(this, "Оберіть оптимізатор!");
            return;
        }

        var optimizer = _optimizers[OptimizationMethodComboBox.SelectedIndex];

        if (optimizer is AlternativePointsMainResultOptimizer && _mainData.AlternativePoints.AreEmpty())
        {
            await MessageBox.Show(this, "У вхідних даних відсутня інформація про альтернативні точки!");
            return;
        }

        var mainResult = _mainResult;

        await VisualizationExtensions.StartAsProgress(this, () => optimizer.Optimize(mainResult));

        StatusTextBlock.Text = $"Оптимізація виконана: {optimizer.Name}.";

        await ShowRoutesAsync();
    }

    private GpuRoadMatrixCalculator GetGpuCalculator(RoadLineGraph lineGraph, RoadSpatialIndex snapIndex)
    {
        if (_gpuCalculator != null && ReferenceEquals(_gpuSnapIndex, snapIndex)) return _gpuCalculator;

        _gpuCalculator?.Dispose();
        _gpuCalculator = null;
        _gpuCalculator = new GpuRoadMatrixCalculator(lineGraph, snapIndex);
        _gpuSnapIndex = snapIndex;

        return _gpuCalculator;
    }

    private void SetUpSolvers(MainData mainData)
    {
        var pathEstimator = new ByDistanceMainResultEstimator(mainData);
        var timeEstimator = new SimpleTimeEstimator(mainData);
        _estimator = new ComplexMainResultEstimator(mainData, pathEstimator, timeEstimator);

        _optimizers =
        [
            new Opt2CarResultOptimizer(_estimator) { Name = "Opt 2" },
            new Opt3CarResultOptimizer(_estimator) { Name = "Opt 3" },
            new OrOptCarResultOptimizer(_estimator) { Name = "Or Opt" },
            new SwapCarResultOptimizer(_estimator) { Name = "Swap" },
            new AlternativePointsMainResultOptimizer(_estimator, mainData) { Name = "Видалення альтернативних" },
            new InsertUnservedMainResultOptimizer(_estimator, mainData) { Name = "Вставка необслужених" },
            new PointTransposeMainResultOptimizer(_estimator, mainData) { Name = "Перекидування точок" },
            new TabuSearchMainResultOptimizer(_estimator, mainData) { Name = "Табу пошук" },
            new DeterministicAnnealingOptimizer(_estimator, mainData, VisualizationConstants.DeterministicAnnealingConfig) { Name = "Deterministic Annealing" },
            ExtensionsMethods.GetBaseOptimizer(_estimator, mainData).WithName("Базовий"),
            ExtensionsMethods.GetAlternativeOptimizer(_estimator, mainData).WithName("Альтернативний"),
            ExtensionsMethods.GetBaseAdvancedOptimizer(_estimator, mainData).WithName("Базовий покращений"),
            ExtensionsMethods.GetAlternativeAdvancedOptimizer(_estimator, mainData).WithName("Альтернативний покращений"),
        ];
    }

    private void FillOptimizerComboBox()
    {
        var previousIndex = OptimizationMethodComboBox.SelectedIndex;

        OptimizationMethodComboBox.Items.Clear();

        foreach (var optimizer in _optimizers!) OptimizationMethodComboBox.Items.Add(optimizer.Name);

        OptimizationMethodComboBox.SelectedIndex = previousIndex >= 0 && previousIndex < _optimizers.Length ? previousIndex : 0;
    }

    private async Task ShowRoutesAsync()
    {
        var data = _mainData!;
        var cars = _mainResult!.Results.Values.ToList();
        var calculator = new RoadMatrixCalculator(RoadNetworkLoader.CurrentLineGraph!, RoadNetworkLoader.CurrentSnapIndex!);

        var routes = await VisualizationExtensions.StartAsProgress(this, "Побудова маршрутів по дорогах...", (messages, fractions) =>
        {
            var result = new List<CarRoute>();
            var legsTotal = cars.Sum(car => Math.Max(0, car.Path.Count - 1));
            var legsDone = 0;

            foreach (var car in cars)
            {
                var latitudes = new List<double>();
                var longitudes = new List<double>();
                double meters = 0;
                var missing = 0;

                for (var i = 0; i + 1 < car.Path.Count; i++)
                {
                    var from = data.GetPoint(car.Path[i].Id);
                    var to = data.GetPoint(car.Path[i + 1].Id);
                    var path = calculator.FindPath(
                        new RoadMatrixPoint(from.Id, from.Coordinates.Latitude, from.Coordinates.Longitude),
                        new RoadMatrixPoint(to.Id, to.Coordinates.Latitude, to.Coordinates.Longitude));

                    if (path == null) missing++;
                    else
                    {
                        meters += path.DistanceMeters;
                        latitudes.AddRange(path.Latitudes);
                        longitudes.AddRange(path.Longitudes);
                    }

                    fractions.Report((double)++legsDone / legsTotal);
                    messages.Report($"Побудова маршрутів по дорогах: {legsDone} / {legsTotal}");
                }

                var route = latitudes.Count > 1 ? new MapRoute(GetCarColor(car.Car.Id), latitudes.ToArray(), longitudes.ToArray()) : null;
                result.Add(new CarRoute(car, route, meters, missing));
            }

            return Task.FromResult(result);
        });

        _routes = routes ?? cars.Select(car => new CarRoute(car, null, 0, 0)).ToList();

        FillVisualizationComboBox();
        UpdateResultView();
    }

    private ScottPlot.Color GetCarColor(int carId)
    {
        if (!_carColors.TryGetValue(carId, out var color)) _carColors[carId] = color = ScottPlot.Color.RandomHue();

        return color;
    }

    private void FillVisualizationComboBox()
    {
        var previousIndex = VisualizationComboBox.SelectedIndex;

        _suspendResultView = true;

        VisualizationComboBox.Items.Clear();
        VisualizationComboBox.Items.Add("Усі маршрути");

        foreach (var route in _routes) VisualizationComboBox.Items.Add($"Авто {route.Result.Car.Id}");

        VisualizationComboBox.SelectedIndex = previousIndex >= 0 && previousIndex < VisualizationComboBox.Items.Count ? previousIndex : AllCarsIndex;

        _suspendResultView = false;
    }

    private void UpdateResultView()
    {
        if (_suspendResultView || _mainResult == null || _mainData == null) return;

        var index = Math.Max(VisualizationComboBox.SelectedIndex, AllCarsIndex);
        var shown = index == AllCarsIndex ? _routes : [_routes[index - 1]];

        _map.SetRoutes(shown.Where(route => route.Route != null).Select(route => route.Route!).ToList());

        ResultTextBox.Text = index == AllCarsIndex ? BuildTotalText() : BuildCarText(_routes[index - 1]);
    }

    private string BuildTotalText()
    {
        var text = new StringBuilder($"Загальна вартість шляхів: {_mainResult!.Estimation.ToFormattedString()}");

        if (_mainResult.UnreachableEdgesCount > 0)
            text.Append($"\nНедосяжних переходів: {_mainResult.UnreachableEdgesCount} (розв'язок недопустимий)");

        if (_unreachablePairs > 0)
            text.Append($"\nНедосяжних пар точок у матриці: {_unreachablePairs} (враховано штрафом)");

        var unserved = _mainData!.CountUnserved(_mainResult);

        if (unserved > 0)
            text.Append($"\nНе обслужено клієнтів: {unserved} (спробуйте оптимізатор «Вставка необслужених»)");

        foreach (var route in _routes) text.Append("\n\n").Append(BuildCarSummary(route));

        return text.ToString();
    }

    private string BuildCarText(CarRoute route)
    {
        var text = new StringBuilder(BuildCarSummary(route));

        text.Append($"\nШлях ({route.Result.Path.Count} точок): {route.Result.Path.ToText()}");

        if (route.Result.UnreachableEdgesCount > 0)
            text.Append($"\nНедосяжних переходів: {route.Result.UnreachableEdgesCount} (маршрут недопустимий)");

        return text.ToString();
    }

    private string BuildCarSummary(CarRoute route)
    {
        var result = route.Result;

        var text = $"Авто {result.Car.Id}: вартість {result.Estimation.ToFormattedString()}, " +
                   $"вага {_mainData!.GetLoad(result).ToFormattedString()}/{result.Car.Capacity}, " +
                   $"по дорогах {route.Meters / 1000:F1} км";

        return route.MissingLegs > 0 ? text + $", не знайдено відрізків: {route.MissingLegs}" : text;
    }

    private void InvalidateResult()
    {
        if (_mainResult == null) return;

        _mainData = null;
        _mainResult = null;
        _estimator = null;
        _optimizers = null;
        _routes = [];

        _suspendResultView = true;
        VisualizationComboBox.Items.Clear();
        OptimizationMethodComboBox.Items.Clear();
        _suspendResultView = false;

        OptimizeButton.IsEnabled = false;
        ResultTextBox.Text = "Дані змінено. Натисніть «Розрахувати».";
        _map.SetRoutes([]);
    }
}
