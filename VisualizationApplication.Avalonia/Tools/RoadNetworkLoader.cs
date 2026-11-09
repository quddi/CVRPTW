using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CVRPTW;
using VisualizationApplication.Avalonia.Other;

namespace VisualizationApplication.Avalonia.Tools;

public static class RoadNetworkLoader
{
    private const string OsmUrl = "https://download.geofabrik.de/europe/ukraine-latest.osm.pbf";
    private const string OsmFileName = "ukraine-latest.osm.pbf";
    private const double BytesInMegabyte = 1024 * 1024;

    private static readonly string DataDirectory =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CVRPTW");

    private static readonly string OsmPath = Path.Combine(DataDirectory, "osm", OsmFileName);

    public static bool IsOsmFilePresent => File.Exists(OsmPath);

    public static RoadNetwork? Current { get; private set; }

    public static RoadSpatialIndex[] CurrentIndexLevels { get; private set; } = [];

    public static RoadSpatialIndex? CurrentSnapIndex { get; private set; }

    public static RoadLineGraph? CurrentLineGraph { get; private set; }

    public static bool IsLoading { get; private set; }

    public static string StatusMessage { get; private set; } = string.Empty;

    public static double? Fraction { get; private set; }

    public static event Action? Changed;

    public static event Action? StateChanged;

    public static event Action? ProgressChanged;

    public static async Task LoadAsync(Window owner, bool download = true)
    {
        if (IsLoading) return;

        var path = OsmPath;

        IsLoading = true;
        StatusMessage = "Завантаження OSM...";
        Fraction = null;
        StateChanged?.Invoke();

        IProgress<string> messages = new Progress<string>(message =>
        {
            StatusMessage = message;
            ProgressChanged?.Invoke();
        });

        IProgress<double?> fractions = new Progress<double?>(fraction =>
        {
            Fraction = fraction;
            ProgressChanged?.Invoke();
        });

        (RoadNetwork Network, RoadSpatialIndex[] Levels, RoadLineGraph LineGraph, RoadSpatialIndex SnapIndex, string? DownloadError)? loaded = null;
        string? loadError = null;

        try
        {
            loaded = await Task.Run(async () =>
            {
                string? downloadError = null;

                try
                {
                    if (download) await OsmDownloader.DownloadAsync(OsmUrl, path, (received, total) =>
                    {
                        messages.Report(total == null
                            ? $"Завантаження OSM: {received / BytesInMegabyte:F0} МБ"
                            : $"Завантаження OSM: {received / BytesInMegabyte:F0} / {total / BytesInMegabyte:F0} МБ");
                        fractions.Report(total == null ? null : (double)received / total.Value);
                    });
                }
                catch (Exception exception) when (File.Exists(path))
                {
                    downloadError = exception.Message;
                }

                fractions.Report(null);

                var road = RoadNetworkCache.LoadOrBuild(path, DataDirectory, messages);
                messages.Report("Побудова індексу доріг...");

                RoadSpatialIndex[] levels =
                [
                    new RoadSpatialIndex(road),
                    new RoadSpatialIndex(road, maxRank: 1, cellSize: 500_000),
                    new RoadSpatialIndex(road, maxRank: 0, cellSize: 1_000_000)
                ];

                messages.Report("Побудова графа поворотів...");
                var lineGraph = RoadLineGraph.Build(road);

                messages.Report("Пошук основної дорожньої мережі...");
                var snapIndex = new RoadSpatialIndex(road, edgeMask: lineGraph.GetLargestStronglyConnectedComponent());

                return ((RoadNetwork Network, RoadSpatialIndex[] Levels, RoadLineGraph LineGraph, RoadSpatialIndex SnapIndex, string? DownloadError)?)
                    (road, levels, lineGraph, snapIndex, downloadError);
            });
        }
        catch (Exception exception)
        {
            loadError = exception.Message;
        }

        if (loaded is not { } result)
        {
            IsLoading = false;
            StateChanged?.Invoke();
            await MessageBox.Show(owner, $"Не вдалося завантажити дорожню мережу: {loadError}");
            return;
        }

        var network = result.Network;
        Current = network;
        CurrentIndexLevels = result.Levels;
        CurrentLineGraph = result.LineGraph;
        CurrentSnapIndex = result.SnapIndex;
        IsLoading = false;
        StateChanged?.Invoke();
        Changed?.Invoke();

        if (!download) return;

        await MessageBox.Show(owner,
            (result.DownloadError == null ? "Файл OSM оновлено.\n" : $"Не вдалося оновити файл ({result.DownloadError}), використано наявний.\n") +
            $"Вершин: {network.NodeCount}, напрямлених ребер: {network.EdgeCount}\n" +
            $"Довжина доріг: {network.EdgeLength.Sum(length => (double)length) / 1000:F1} км\n" +
            $"Заборон поворотів: {network.ForbiddenTurns.Length} (обмежень застосовано: {network.RestrictionsApplied}, " +
            $"не підтримується: {network.RestrictionsUnsupported})");
    }
}
