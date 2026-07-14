using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimdCalculations.Cpu.ParallelComputeEngine.Int;

public partial class IntCpuParallelComputeEngine
{
    public void ExecuteParallel(int[] left, OperationType operation, ref Int128 result)
    {
        switch (operation)
        {
            case OperationType.Addition:
                result = ExecuteParallelAddition(left.ToArray());
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    private Int128 ExecuteParallelAddition(int[] data)
    {
        int totalElements = data.Length;
        int vectorSize = Vector<int>.Count;
        
        long globalSum = 0;
        object lockObj = new object();

        Parallel.For(0, _numBlocks, _parallelOptions, 
        () => 0L,
        (blockIdx, state, localSum) =>
        {
            int totalVectors = totalElements / vectorSize;
            int vectorsPerCore = totalVectors / _numBlocks;
            int elementsPerCore = vectorsPerCore * vectorSize;

            int startIdx = blockIdx * elementsPerCore;
            int endIdx = (blockIdx == _numBlocks - 1)
                ? totalElements
                : startIdx + elementsPerCore;

            if (startIdx >= totalElements) return localSum;

            ReadOnlySpan<int> localSpan = data.AsSpan(startIdx, endIdx - startIdx);
            
            Vector<long> sumLow = Vector<long>.Zero;
            Vector<long> sumHigh = Vector<long>.Zero;

            int i = 0;
            for (; i + vectorSize <= localSpan.Length; i += vectorSize)
            {
                ref int ptr = ref MemoryMarshal.GetReference(localSpan.Slice(i));
                Vector<int> v = Unsafe.As<int, Vector<int>>(ref ptr);

                Vector.Widen(v, out Vector<long> low, out Vector<long> high);
                
                sumLow += low;
                sumHigh += high;
            }

            long threadTotal = Vector.Sum(sumLow) + Vector.Sum(sumHigh);

            for (; i < localSpan.Length; i++)
            {
                threadTotal += localSpan[i];
            }

            return localSum + threadTotal;
        },
        (localSum) => 
        {
            lock (lockObj) { globalSum += localSum; }
        });

        return globalSum;
    }
}