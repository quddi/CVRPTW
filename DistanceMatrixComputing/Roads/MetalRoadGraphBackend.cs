using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using CVRPTW;
using SharpMetal.Foundation;
using SharpMetal.Metal;
using static DistanceMatrixComputing.Roads.RoadGraphKernelConstants;

namespace DistanceMatrixComputing.Roads;

[SupportedOSPlatform("macos")]
internal sealed unsafe class MetalRoadGraphBackend : IRoadGraphBackend
{
    private static readonly string ShaderSource = $@"
#include <metal_stdlib>
using namespace metal;

constant uint INF_BITS = 0x7F800000u;
constant int STATE_THRESHOLD = {StateThreshold};
constant int STATE_FAR = {StateFarCount};
constant int STATE_MOVE = {StateMoveCount};

kernel void fill_dist(
    device uint* dist [[buffer(0)]],
    constant uint& total [[buffer(1)]],
    uint gid [[thread_position_in_grid]],
    uint grid [[threads_per_grid]])
{{
    for (uint i = gid; i < total; i += grid) dist[i] = INF_BITS;
}}

kernel void seed(
    device atomic_uint* dist [[buffer(0)]],
    device atomic_uint* flags [[buffer(1)]],
    device int* list [[buffer(2)]],
    device atomic_int* state [[buffer(3)]],
    device const int* seedVertices [[buffer(4)]],
    device const int* seedSlots [[buffer(5)]],
    device const float* seedValues [[buffer(6)]],
    constant int& seedCount [[buffer(7)]],
    constant int& batch [[buffer(8)]],
    uint gid [[thread_position_in_grid]])
{{
    if ((int)gid >= seedCount) return;

    int v = seedVertices[gid];
    atomic_fetch_min_explicit(&dist[(uint)v * (uint)batch + (uint)seedSlots[gid]], as_type<uint>(seedValues[gid]), memory_order_relaxed);

    if (atomic_exchange_explicit(&flags[v], 1u, memory_order_relaxed) == 0u)
        list[atomic_fetch_add_explicit(&state[0], 1, memory_order_relaxed)] = v;
}}

kernel void relax(
    device const int* offsets [[buffer(0)]],
    device const int* targets [[buffer(1)]],
    device const float* weights [[buffer(2)]],
    device atomic_uint* dist [[buffer(3)]],
    device uint* curFlags [[buffer(4)]],
    device atomic_uint* nextFlags [[buffer(5)]],
    device const int* curList [[buffer(6)]],
    device int* nextList [[buffer(7)]],
    device atomic_int* state [[buffer(8)]],
    device atomic_uint* farFlags [[buffer(9)]],
    device int* farList [[buffer(10)]],
    constant int& slot [[buffer(11)]],
    constant int& batch [[buffer(12)]],
    uint gid [[thread_position_in_grid]],
    uint grid [[threads_per_grid]])
{{
    int count = atomic_load_explicit(&state[slot], memory_order_relaxed);
    float threshold = as_type<float>(atomic_load_explicit(&state[STATE_THRESHOLD], memory_order_relaxed));

    int total = count * batch;

    for (int k = (int)gid; k < total; k += (int)grid)
    {{
        int i = k / batch;
        int s = k - i * batch;
        int v = curList[i];
        if (s == 0) curFlags[v] = 0u;

        uint dv = atomic_load_explicit(&dist[(uint)v * (uint)batch + (uint)s], memory_order_relaxed);
        if (dv >= INF_BITS) continue;

        float d = as_type<float>(dv);

        if (d >= threshold)
        {{
            if (atomic_exchange_explicit(&farFlags[v], 1u, memory_order_relaxed) == 0u)
                farList[atomic_fetch_add_explicit(&state[STATE_FAR], 1, memory_order_relaxed)] = v;
            continue;
        }}

        float candidate = d + weights[v];
        uint nd = as_type<uint>(candidate);
        int end = offsets[v + 1];

        for (int t = offsets[v]; t < end; t++)
        {{
            int u = targets[t];
            uint index = (uint)u * (uint)batch + (uint)s;

            if (nd >= atomic_load_explicit(&dist[index], memory_order_relaxed)) continue;
            if (nd >= atomic_fetch_min_explicit(&dist[index], nd, memory_order_relaxed)) continue;

            if (candidate < threshold)
            {{
                if (atomic_exchange_explicit(&nextFlags[u], 1u, memory_order_relaxed) == 0u)
                    nextList[atomic_fetch_add_explicit(&state[slot + 1], 1, memory_order_relaxed)] = u;
            }}
            else if (atomic_exchange_explicit(&farFlags[u], 1u, memory_order_relaxed) == 0u)
            {{
                farList[atomic_fetch_add_explicit(&state[STATE_FAR], 1, memory_order_relaxed)] = u;
            }}
        }}
    }}
}}

kernel void control(
    device atomic_int* state [[buffer(0)]],
    constant int& slot [[buffer(1)]],
    constant float& delta [[buffer(2)]],
    uint gid [[thread_position_in_grid]])
{{
    if (gid != 0) return;

    int far = atomic_load_explicit(&state[STATE_FAR], memory_order_relaxed);

    if (atomic_load_explicit(&state[slot + 1], memory_order_relaxed) == 0 && far > 0)
    {{
        float threshold = as_type<float>(atomic_load_explicit(&state[STATE_THRESHOLD], memory_order_relaxed));
        atomic_store_explicit(&state[STATE_THRESHOLD], as_type<int>(threshold + delta), memory_order_relaxed);
        atomic_store_explicit(&state[STATE_MOVE], far, memory_order_relaxed);
        atomic_store_explicit(&state[STATE_FAR], 0, memory_order_relaxed);
    }}
    else
    {{
        atomic_store_explicit(&state[STATE_MOVE], 0, memory_order_relaxed);
    }}
}}

kernel void move_far(
    device atomic_int* state [[buffer(0)]],
    device uint* farFlags [[buffer(1)]],
    device const int* farList [[buffer(2)]],
    device atomic_uint* nextFlags [[buffer(3)]],
    device int* nextList [[buffer(4)]],
    constant int& slot [[buffer(5)]],
    uint gid [[thread_position_in_grid]],
    uint grid [[threads_per_grid]])
{{
    int count = atomic_load_explicit(&state[STATE_MOVE], memory_order_relaxed);

    for (int i = (int)gid; i < count; i += (int)grid)
    {{
        int v = farList[i];
        farFlags[v] = 0u;

        if (atomic_exchange_explicit(&nextFlags[v], 1u, memory_order_relaxed) == 0u)
            nextList[atomic_fetch_add_explicit(&state[slot + 1], 1, memory_order_relaxed)] = v;
    }}
}}

kernel void gather(
    device const uint* dist [[buffer(0)]],
    device const int* vertices [[buffer(1)]],
    device float* output [[buffer(2)]],
    constant int& total [[buffer(3)]],
    constant int& batch [[buffer(4)]],
    uint gid [[thread_position_in_grid]])
{{
    if ((int)gid >= total) return;

    int g = (int)gid / batch;
    int s = (int)gid % batch;
    output[gid] = as_type<float>(dist[(uint)vertices[g] * (uint)batch + (uint)s]);
}}
";

    private readonly MTLDevice _device;
    private readonly MTLCommandQueue _queue;
    private readonly MTLComputePipelineState _fill;
    private readonly MTLComputePipelineState _seed;
    private readonly MTLComputePipelineState _relax;
    private readonly MTLComputePipelineState _control;
    private readonly MTLComputePipelineState _move;
    private readonly MTLComputePipelineState _gather;

    private MTLBuffer _offsets, _targets, _weights, _dist, _flags0, _flags1, _list0, _list1, _farFlags, _farList, _state;
    private int _vertexCount = -1;

    public MetalRoadGraphBackend()
    {
        _device = MTLDevice.CreateSystemDefaultDevice();
        if (_device.NativePtr == IntPtr.Zero) throw new InvalidOperationException("Metal device is not available.");

        NSString source = ShaderSource;
        var error = new NSError();
        var library = _device.NewLibrary(source, new MTLCompileOptions(), ref error);
        if (library.NativePtr == IntPtr.Zero)
            throw new InvalidOperationException($"Failed to compile Metal shader: {error.LocalizedDescription}");

        _fill = CreatePipeline(library, "fill_dist");
        _seed = CreatePipeline(library, "seed");
        _relax = CreatePipeline(library, "relax");
        _control = CreatePipeline(library, "control");
        _move = CreatePipeline(library, "move_far");
        _gather = CreatePipeline(library, "gather");
        _queue = _device.NewCommandQueue();
    }

    public string DeviceName => _device.Name.ToString() ?? "Apple Metal Device";

    public long MemoryBudgetBytes => (long)(_device.RecommendedMaxWorkingSetSize / 2);

    private MTLComputePipelineState CreatePipeline(MTLLibrary library, string name)
    {
        NSString functionName = name;
        var function = library.NewFunction(functionName);
        var error = new NSError();
        var pipeline = _device.NewComputePipelineState(function, ref error);

        if (pipeline.NativePtr == IntPtr.Zero)
            throw new InvalidOperationException($"Failed to create Metal pipeline {name}: {error.LocalizedDescription}");

        return pipeline;
    }

    public void Upload(RoadSubgraph graph, int maxBatch)
    {
        ReleaseGraph();

        var count = graph.VertexCount;
        var flagBytes = (long)count * sizeof(uint);

        _offsets = CreateBuffer(graph.Offsets);
        _targets = CreateBuffer(graph.Targets);
        _weights = CreateBuffer(graph.Weights);
        _dist = CreateEmpty((long)count * maxBatch * sizeof(uint));
        _flags0 = CreateEmpty(flagBytes);
        _flags1 = CreateEmpty(flagBytes);
        _farFlags = CreateEmpty(flagBytes);
        _list0 = CreateEmpty((long)count * sizeof(int));
        _list1 = CreateEmpty((long)count * sizeof(int));
        _farList = CreateEmpty((long)count * sizeof(int));
        _state = CreateEmpty(StateLength * sizeof(int));

        foreach (var flags in new[] { _flags0, _flags1, _farFlags }) NativeMemory.Clear((void*)flags.Contents, (nuint)flagBytes);

        _vertexCount = count;
    }

    public float[] Run(int batch, float delta, int[] seedVertices, int[] seedSlots, float[] seedValues, int[] gatherVertices,
        out int iterations, out long processed)
    {
        if (_vertexCount < 0) throw new InvalidOperationException("Graph is not uploaded.");

        using var seedVertexBuffer = new BufferScope(CreateBuffer(seedVertices));
        using var seedSlotBuffer = new BufferScope(CreateBuffer(seedSlots));
        using var seedValueBuffer = new BufferScope(CreateBuffer(seedValues));
        using var gatherBuffer = new BufferScope(CreateBuffer(gatherVertices));

        var outputLength = gatherVertices.Length * batch;
        using var outputBuffer = new BufferScope(CreateEmpty((long)outputLength * sizeof(float)));

        var state = new Span<int>((void*)_state.Contents, StateLength);
        var counts = state[..(ChunkIterations + 1)];
        state.Clear();
        state[StateThreshold] = InitialThreshold(delta);

        var commandBuffer = _queue.CommandBuffer();
        var encoder = commandBuffer.ComputeCommandEncoder();

        encoder.SetComputePipelineState(_fill);
        encoder.SetBuffer(_dist, 0, 0);
        SetInt(encoder, _vertexCount * batch, 1);
        DispatchGrid(encoder, GpuGridThreads);

        if (seedVertices.Length > 0)
        {
            encoder.SetComputePipelineState(_seed);
            encoder.SetBuffer(_dist, 0, 0);
            encoder.SetBuffer(_flags0, 0, 1);
            encoder.SetBuffer(_list0, 0, 2);
            encoder.SetBuffer(_state, 0, 3);
            encoder.SetBuffer(seedVertexBuffer.Buffer, 0, 4);
            encoder.SetBuffer(seedSlotBuffer.Buffer, 0, 5);
            encoder.SetBuffer(seedValueBuffer.Buffer, 0, 6);
            SetInt(encoder, seedVertices.Length, 7);
            SetInt(encoder, batch, 8);
            DispatchGrid(encoder, seedVertices.Length);
        }

        iterations = 0;
        processed = 0;

        while (true)
        {
            for (var slot = 0; slot < ChunkIterations; slot++)
            {
                var even = slot % 2 == 0;
                var nextFlags = even ? _flags1 : _flags0;
                var nextList = even ? _list1 : _list0;

                encoder.SetComputePipelineState(_relax);
                encoder.SetBuffer(_offsets, 0, 0);
                encoder.SetBuffer(_targets, 0, 1);
                encoder.SetBuffer(_weights, 0, 2);
                encoder.SetBuffer(_dist, 0, 3);
                encoder.SetBuffer(even ? _flags0 : _flags1, 0, 4);
                encoder.SetBuffer(nextFlags, 0, 5);
                encoder.SetBuffer(even ? _list0 : _list1, 0, 6);
                encoder.SetBuffer(nextList, 0, 7);
                encoder.SetBuffer(_state, 0, 8);
                encoder.SetBuffer(_farFlags, 0, 9);
                encoder.SetBuffer(_farList, 0, 10);
                SetInt(encoder, slot, 11);
                SetInt(encoder, batch, 12);
                DispatchGrid(encoder, GpuGridThreads);

                if (delta <= 0) continue;

                encoder.SetComputePipelineState(_control);
                encoder.SetBuffer(_state, 0, 0);
                SetInt(encoder, slot, 1);
                SetFloat(encoder, delta, 2);
                DispatchGrid(encoder, 1);

                encoder.SetComputePipelineState(_move);
                encoder.SetBuffer(_state, 0, 0);
                encoder.SetBuffer(_farFlags, 0, 1);
                encoder.SetBuffer(_farList, 0, 2);
                encoder.SetBuffer(nextFlags, 0, 3);
                encoder.SetBuffer(nextList, 0, 4);
                SetInt(encoder, slot, 5);
                DispatchGrid(encoder, GpuGridThreads);
            }

            encoder.EndEncoding();
            Execute(commandBuffer);

            var empty = counts.IndexOf(0);
            foreach (var value in counts[..(empty >= 0 ? empty : ChunkIterations)]) processed += value;

            if (empty >= 0)
            {
                iterations += empty;
                break;
            }

            iterations += ChunkIterations;

            var carried = counts[ChunkIterations];
            counts.Clear();
            counts[0] = carried;

            commandBuffer = _queue.CommandBuffer();
            encoder = commandBuffer.ComputeCommandEncoder();
        }

        commandBuffer = _queue.CommandBuffer();
        encoder = commandBuffer.ComputeCommandEncoder();
        encoder.SetComputePipelineState(_gather);
        encoder.SetBuffer(_dist, 0, 0);
        encoder.SetBuffer(gatherBuffer.Buffer, 0, 1);
        encoder.SetBuffer(outputBuffer.Buffer, 0, 2);
        SetInt(encoder, outputLength, 3);
        SetInt(encoder, batch, 4);
        DispatchGrid(encoder, outputLength);
        encoder.EndEncoding();
        Execute(commandBuffer);

        return new ReadOnlySpan<float>((void*)outputBuffer.Buffer.Contents, outputLength).ToArray();
    }

    private static void Execute(MTLCommandBuffer commandBuffer)
    {
        commandBuffer.Commit();
        commandBuffer.WaitUntilCompleted();

        if (commandBuffer.Status == MTLCommandBufferStatus.Error)
            throw new InvalidOperationException($"Metal command buffer failed: {commandBuffer.Error.LocalizedDescription}");
    }

    private static void SetInt(MTLComputeCommandEncoder encoder, int value, ulong index) =>
        encoder.SetBytes((IntPtr)(&value), sizeof(int), index);

    private static void SetFloat(MTLComputeCommandEncoder encoder, float value, ulong index) =>
        encoder.SetBytes((IntPtr)(&value), sizeof(float), index);

    private static void DispatchGrid(MTLComputeCommandEncoder encoder, int threads)
    {
        if (threads <= 0) return;

        encoder.DispatchThreads(
            new MTLSize { width = (ulong)threads, height = 1, depth = 1 },
            new MTLSize { width = (ulong)Math.Min(threads, ThreadgroupSize), height = 1, depth = 1 });
    }

    private MTLBuffer CreateBuffer<T>(T[] data) where T : unmanaged
    {
        if (data.Length == 0) return CreateEmpty(sizeof(int));

        fixed (T* pointer = data)
        {
            var buffer = _device.NewBuffer((IntPtr)pointer, (ulong)data.Length * (ulong)sizeof(T), MTLResourceOptions.ResourceStorageModeShared);
            return Check(buffer);
        }
    }

    private MTLBuffer CreateEmpty(long bytes) =>
        Check(_device.NewBuffer((ulong)Math.Max(bytes, sizeof(int)), MTLResourceOptions.ResourceStorageModeShared));

    private static MTLBuffer Check(MTLBuffer buffer)
    {
        if (buffer.NativePtr == IntPtr.Zero) throw new OutOfMemoryException("Failed to allocate Metal buffer.");

        return buffer;
    }

    private void ReleaseGraph()
    {
        if (_vertexCount < 0) return;

        foreach (var buffer in new[] { _offsets, _targets, _weights, _dist, _flags0, _flags1, _list0, _list1, _farFlags, _farList, _state })
            buffer.Dispose();

        _vertexCount = -1;
    }

    public void Dispose()
    {
        ReleaseGraph();

        foreach (var pipeline in new[] { _fill, _seed, _relax, _control, _move, _gather }) pipeline.Dispose();

        _queue.Dispose();
        _device.Dispose();
    }

    private readonly struct BufferScope(MTLBuffer buffer) : IDisposable
    {
        public MTLBuffer Buffer { get; } = buffer;

        public void Dispose() => Buffer.Dispose();
    }
}
