using CVRPTW;

namespace DistanceMatrixComputing.Roads;

internal interface IRoadGraphBackend : IDisposable
{
    string DeviceName { get; }

    long MemoryBudgetBytes { get; }

    void Upload(RoadSubgraph graph, int maxBatch);

    float[] Run(int batch, float delta, int[] seedVertices, int[] seedSlots, float[] seedValues, int[] gatherVertices,
        out int iterations, out long processed);
}

internal static class RoadGraphKernelConstants
{
    public const uint InfinityBits = 0x7F800000u;

    public const int ChunkIterations = 64;

    public const int StateThreshold = ChunkIterations + 1;

    public const int StateFarCount = ChunkIterations + 2;

    public const int StateMoveCount = ChunkIterations + 3;

    public const int StateLength = ChunkIterations + 4;

    public const int GpuGridThreads = 131_072;

    public const int CpuGridThreads = 2_048;

    public const int ThreadgroupSize = 256;

    public static int InitialThreshold(float delta) => delta > 0 ? BitConverter.SingleToInt32Bits(delta) : (int)InfinityBits;
}
