using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using CVRPTW;
using VisualizationApplication.Avalonia.Map;
using VisualizationApplication.Avalonia.Tools;

namespace VisualizationApplication.Avalonia;

public partial class MainWindow : Window
{
    private const string DefaultTitle = "CVRPTW";
    private const int ResultTabIndex = 3;

    private static readonly FilePickerFileType ScenarioFileType = new("Сценарій (*.json)") { Patterns = ["*.json"] };

    private readonly ObservableCollection<ScenarioClient> _clients = new();
    private readonly ObservableCollection<ScenarioCar> _cars = new();
    private readonly ScenarioMap _map;
    private bool _suspendRefresh;

    public MainWindow()
    {
        InitializeComponent();

        ClientsGrid.ItemsSource = _clients;
        CarsGrid.ItemsSource = _cars;

        _map = new ScenarioMap(MapPlot) { Clients = _clients };
        _map.Clicked += MapClickedHandler;
        _map.TooManyRoadsChanged += tooMany => RoadsHintBorder.IsVisible = tooMany && TilesCheckBox.IsChecked != true;
        _map.TilesEnabled = true;
        _map.Roads.IsVisible = false;
        TilesCheckBox.IsCheckedChanged += (_, _) =>
        {
            _map.TilesEnabled = TilesCheckBox.IsChecked == true;

            if (TilesCheckBox.IsChecked != true) RoadsCheckBox.IsChecked = true;

            AttributionBorder.IsVisible = TilesCheckBox.IsChecked == true;
            RoadsHintBorder.IsVisible = false;
        };
        RoadsCheckBox.IsCheckedChanged += (_, _) =>
        {
            _map.Roads.IsVisible = RoadsCheckBox.IsChecked == true;
            _map.Refresh();
        };
        _map.SetRoads(RoadNetworkLoader.Current, RoadNetworkLoader.CurrentIndexLevels, RoadNetworkLoader.CurrentSnapIndex);

        _clients.CollectionChanged += (_, _) => DataChangedHandler();
        _cars.CollectionChanged += (_, _) => InvalidateResult();
        ClientsGrid.CellEditEnded += (_, _) => DataChangedHandler();
        CarsGrid.CellEditEnded += (_, _) => InvalidateResult();
        ClientsGrid.SelectionChanged += (_, _) =>
        {
            _map.SelectedClient = ClientsGrid.SelectedItem as ScenarioClient;
            RefreshMap();
        };
        DepotLatitudeTextBox.TextChanged += (_, _) => DataChangedHandler();
        DepotLongitudeTextBox.TextChanged += (_, _) => DataChangedHandler();
        SnapThresholdTextBox.TextChanged += (_, _) => DataChangedHandler();
        AverageSpeedTextBox.TextChanged += (_, _) => InvalidateResult();
        AlternativeGroupsTextBox.TextChanged += (_, _) => InvalidateResult();

        LoadOsmButton.Click += async (_, _) => await RoadNetworkLoader.LoadAsync(this);
        ZoomButton.Click += (_, _) => _map.ZoomToAll();
        ZoomNetworkButton.Click += (_, _) => _map.ZoomToNetwork();

        UpdateLoadingState();
        RoadNetworkLoader.Changed += RoadsChangedHandler;
        RoadNetworkLoader.StateChanged += UpdateLoadingState;
        RoadNetworkLoader.ProgressChanged += UpdateLoadingProgress;
        Closed += (_, _) =>
        {
            RoadNetworkLoader.Changed -= RoadsChangedHandler;
            RoadNetworkLoader.StateChanged -= UpdateLoadingState;
            RoadNetworkLoader.ProgressChanged -= UpdateLoadingProgress;
            _map.Dispose();
            _gpuCalculator?.Dispose();
        };

        NewButton.Click += (_, _) => ShowScenario(new Scenario(), "Створено порожній сценарій.", DefaultTitle);
        LoadButton.Click += LoadButtonClickHandler;
        SaveButton.Click += SaveButtonClickHandler;
        CalculateButton.Click += CalculateButtonClickHandler;
        OptimizeButton.Click += OptimizeButtonClickHandler;
        VisualizationComboBox.SelectionChanged += (_, _) => UpdateResultView();
        AddClientButton.Click += (_, _) => _clients.Add(new ScenarioClient { Id = NextId(_clients.Select(client => client.Id)) });
        AddCarButton.Click += (_, _) => _cars.Add(new ScenarioCar { Id = NextId(_cars.Select(car => car.Id)) });
        RemoveClientButton.Click += (_, _) => Remove(ClientsGrid, _clients);
        RemoveCarButton.Click += (_, _) => Remove(CarsGrid, _cars);

        OptimizeButton.IsEnabled = false;
        ResultTextBox.Text = "Результат з'явиться після розрахунку.";

        ShowScenario(new Scenario(), string.Empty, DefaultTitle);

        Opened += async (_, _) =>
        {
            _map.ZoomToAll();

            if (RoadNetworkLoader.IsOsmFilePresent) await RoadNetworkLoader.LoadAsync(this, download: false);
        };
    }

    private static int NextId(IEnumerable<int> ids) => ids.DefaultIfEmpty(0).Max() + 1;

    private static void Remove<T>(DataGrid grid, ObservableCollection<T> items)
    {
        if (grid.SelectedItem is T selected) items.Remove(selected);
    }

    private void DataChangedHandler()
    {
        InvalidateResult();
        RefreshMap();
    }

    private void ShowScenario(Scenario scenario, string status, string title)
    {
        _suspendRefresh = true;

        DepotLatitudeTextBox.Text = scenario.Depot?.Latitude.ToString(CultureInfo.InvariantCulture);
        DepotLongitudeTextBox.Text = scenario.Depot?.Longitude.ToString(CultureInfo.InvariantCulture);
        AverageSpeedTextBox.Text = scenario.AverageSpeedKmh.ToString(CultureInfo.InvariantCulture);
        SnapThresholdTextBox.Text = scenario.SnapThresholdMeters.ToString(CultureInfo.InvariantCulture);
        AlternativeGroupsTextBox.Text = string.Join("; ", scenario.AlternativeGroups.Select(group => string.Join(",", group)));

        _clients.Clear();
        foreach (var client in scenario.Clients) _clients.Add(client);

        _cars.Clear();
        foreach (var car in scenario.Cars) _cars.Add(car);

        Title = title;
        StatusTextBlock.Text = status;

        _suspendRefresh = false;
        InvalidateResult();
        RefreshMap();
        _map.ZoomToAll();
    }

    private void RefreshMap()
    {
        if (_suspendRefresh) return;

        _map.Depot = ReadDepot();
        _map.SnapThresholdMeters = TryParseDouble(SnapThresholdTextBox.Text, out var threshold) && threshold >= 0
            ? threshold
            : Constants.DefaultSnapThresholdMeters;
        _map.Refresh();

        SpecialPointsTextBlock.Text = _map.SpecialPointsCount > 0 ? $"Особливих точок: {_map.SpecialPointsCount}" : string.Empty;
    }

    private ScenarioDepot? ReadDepot() =>
        TryParseDouble(DepotLatitudeTextBox.Text, out var latitude) && TryParseDouble(DepotLongitudeTextBox.Text, out var longitude)
            ? new ScenarioDepot { Latitude = latitude, Longitude = longitude }
            : null;

    private void RoadsChangedHandler()
    {
        _map.SetRoads(RoadNetworkLoader.Current, RoadNetworkLoader.CurrentIndexLevels, RoadNetworkLoader.CurrentSnapIndex);
        InvalidateResult();
        RefreshMap();
        _map.ZoomToAll();
    }

    private void UpdateLoadingState()
    {
        var loading = RoadNetworkLoader.IsLoading;

        LoadingBanner.IsVisible = loading;
        CalculateButton.IsEnabled = !loading;
        LoadOsmButton.IsEnabled = !loading;
        ToolTip.SetTip(CalculateButton, loading ? "Недоступно, поки завантажується дорожня мережа" : null);

        if (loading)
        {
            ToolTip.SetTip(LoadOsmButton, "Недоступно, поки завантажується дорожня мережа");
            UpdateLoadingProgress();
        }
        else if (RoadNetworkLoader.IsOsmFilePresent)
        {
            LoadOsmButton.ClearValue(TemplatedControl.BackgroundProperty);
            LoadOsmButton.ClearValue(TemplatedControl.ForegroundProperty);
            ToolTip.SetTip(LoadOsmButton, null);
        }
        else
        {
            LoadOsmButton.Background = Brushes.SeaGreen;
            LoadOsmButton.Foreground = Brushes.White;
            ToolTip.SetTip(LoadOsmButton, "Файл OSM ще не завантажено");
        }
    }

    private void UpdateLoadingProgress()
    {
        LoadingTextBlock.Text = RoadNetworkLoader.StatusMessage;

        if (RoadNetworkLoader.Fraction is { } fraction)
        {
            LoadingProgressBar.IsIndeterminate = false;
            LoadingProgressBar.Value = fraction;
        }
        else
        {
            LoadingProgressBar.IsIndeterminate = true;
        }
    }

    private void MapClickedHandler(MapClick click)
    {
        var latitude = Math.Round(click.Latitude, 6);
        var longitude = Math.Round(click.Longitude, 6);

        if (DepotRadio.IsChecked == true)
        {
            DepotLatitudeTextBox.Text = latitude.ToString(CultureInfo.InvariantCulture);
            DepotLongitudeTextBox.Text = longitude.ToString(CultureInfo.InvariantCulture);
        }
        else if (ClientRadio.IsChecked == true)
        {
            var client = new ScenarioClient { Id = NextId(_clients.Select(existing => existing.Id)), Latitude = latitude, Longitude = longitude };
            _clients.Add(client);
            SelectClient(client);
        }
        else if (click.NearbyClient != null)
        {
            SelectClient(click.NearbyClient);
        }
    }

    private void SelectClient(ScenarioClient client)
    {
        MainTabs.SelectedIndex = 1;
        ClientsGrid.SelectedItem = client;
        ClientsGrid.ScrollIntoView(client, null);
    }

    private async void LoadButtonClickHandler(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Оберіть файл сценарію",
            AllowMultiple = false,
            FileTypeFilter = [ScenarioFileType]
        });

        if (files.Count == 0) return;

        try
        {
            await using var stream = await files[0].OpenReadAsync();
            var scenario = ScenarioSerializer.Load(stream);

            var errors = scenario.Validate();
            ShowScenario(scenario,
                errors.Count == 0 ? $"Завантажено: {files[0].Name}" : "Завантажено з помилками:\n" + string.Join("\n", errors),
                $"{DefaultTitle} — {files[0].Name}");
        }
        catch (Exception exception) when (exception is IOException or System.Text.Json.JsonException or InvalidDataException)
        {
            await MessageBox.Show(this, $"Не вдалося завантажити файл: {exception.Message}");
        }
    }

    private async void SaveButtonClickHandler(object? sender, RoutedEventArgs e)
    {
        if (!TryReadScenario(out var scenario, out var error))
        {
            await MessageBox.Show(this, error);
            return;
        }

        var errors = scenario.Validate();
        if (errors.Count > 0)
        {
            await MessageBox.Show(this, "Сценарій не збережено:\n" + string.Join("\n", errors));
            return;
        }

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Зберегти сценарій",
            DefaultExtension = "json",
            SuggestedFileName = "scenario.json",
            FileTypeChoices = [ScenarioFileType]
        });

        if (file == null) return;

        try
        {
            await using var stream = await file.OpenWriteAsync();
            stream.SetLength(0);
            ScenarioSerializer.Save(scenario, stream);
            StatusTextBlock.Text = $"Збережено: {file.Name}";
            Title = $"{DefaultTitle} — {file.Name}";
        }
        catch (IOException exception)
        {
            await MessageBox.Show(this, $"Не вдалося зберегти файл: {exception.Message}");
        }
    }

    private bool TryReadScenario(out Scenario scenario, out string error)
    {
        scenario = new Scenario();
        error = string.Empty;

        if (!TryParseDouble(AverageSpeedTextBox.Text, out var speed))
        {
            error = "Середня швидкість: некоректне число.";
            return false;
        }

        scenario.AverageSpeedKmh = speed;

        if (!TryParseDouble(SnapThresholdTextBox.Text, out var threshold))
        {
            error = "Поріг відстані до дороги: некоректне число.";
            return false;
        }

        scenario.SnapThresholdMeters = threshold;

        var hasLatitude = !string.IsNullOrWhiteSpace(DepotLatitudeTextBox.Text);
        var hasLongitude = !string.IsNullOrWhiteSpace(DepotLongitudeTextBox.Text);

        if (hasLatitude || hasLongitude)
        {
            if (!TryParseDouble(DepotLatitudeTextBox.Text, out var latitude) ||
                !TryParseDouble(DepotLongitudeTextBox.Text, out var longitude))
            {
                error = "Склад: задайте обидві координати числами.";
                return false;
            }

            scenario.Depot = new ScenarioDepot { Latitude = latitude, Longitude = longitude };
        }

        if (!TryParseGroups(AlternativeGroupsTextBox.Text, scenario))
        {
            error = "Групи альтернатив: очікується формат «1,2,3; 4,5».";
            return false;
        }

        scenario.Clients = _clients.ToList();
        scenario.Cars = _cars.ToList();

        return true;
    }

    private static bool TryParseDouble(string? text, out double value) =>
        double.TryParse(text?.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private static bool TryParseGroups(string? text, Scenario scenario)
    {
        foreach (var groupText in (text ?? string.Empty).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var ids = groupText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (!ids.All(id => int.TryParse(id, out _))) return false;

            scenario.AlternativeGroups.Add(ids.Select(int.Parse).ToList());
        }

        return true;
    }
}
