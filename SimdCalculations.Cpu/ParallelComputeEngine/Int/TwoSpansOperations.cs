using System.Numerics;
using SimdCalculations.Cpu.Providers;

namespace SimdCalculations.Cpu.ParallelComputeEngine;

public class IntCpuParallelComputeEngine : ICpuParallelComputeEngine<int>
{
    private readonly int _numBlocks;
    private readonly ParallelOptions _parallelOptions;
    
    public IntCpuParallelComputeEngine()
    {
        _numBlocks = HardwareProvider.GetOptimalCoreCount();

        _parallelOptions = new ParallelOptions()
        {
            MaxDegreeOfParallelism = HardwareProvider.GetOptimalCoreCount()
        };
    }

    public void ExecuteParallel(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result, OperationType operation)
    {
        throw new NotImplementedException();
    }

    public void ExecuteParallel(Span<int> left, int scalar, OperationType operation)
    {
        throw new NotImplementedException();
    }

    public void ExecuteParallel(ReadOnlySpan<int> left, OperationType operation, ref Int128 result)
    {
        result = ExecuteParallelAddition(left.ToArray());
    }

    private Int128 ExecuteParallelAddition(int[] data)
    {
        int totalElements = data.Length;
        int vectorSize = Vector<int>.Count;

        int totalVectors = totalElements / vectorSize;
        int vectorsPerCore = totalVectors / _numBlocks;
        int elementsPerCore = vectorsPerCore * vectorSize;

        long[] partialSums = new long[_numBlocks];

        Parallel.For(0, _numBlocks, _parallelOptions, blockIdx =>
        {
            Vector<int> vectorSum = Vector<int>.Zero;

            int startIdx = blockIdx * elementsPerCore;
            int endIdx = (blockIdx == _numBlocks - 1)
                ? totalVectors * vectorSize
                : startIdx + elementsPerCore;

            if (endIdx > totalElements) endIdx = totalElements;
            int localLength = endIdx - startIdx;

            ReadOnlySpan<int> localSpan = new ReadOnlySpan<int>(data, startIdx, localLength);

            for (int i = 0; i + vectorSize <= localLength; i += vectorSize)
            {
                vectorSum += new Vector<int>(localSpan.Slice(i, vectorSize));
            }

            partialSums[blockIdx] = Vector.Sum(vectorSum);

        });

        long sum = 0L;
        foreach (var s in partialSums)
            sum += s;

        int elementsProcessed = totalVectors * vectorSize;
        for (int i = elementsProcessed; i < totalElements; i++)
            sum += data[i];

        return sum;
    }
}