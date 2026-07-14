using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SimdCalculations.Cpu.ComputeEngine.Int;

public partial class IntCpuComputeEngine
{
    public void Execute(int[] left, OperationType operation, ref Int128 result)
    {
        switch (operation)
        {
            case OperationType.Addition:
                result = ExecuteAddition(left);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }
    
    private Int128 ExecuteAddition(int[] data)
    {
        int totalElements = data.Length;
        int vectorSize = Vector<int>.Count;
    
        ReadOnlySpan<int> dataSpan = data.AsSpan();

        Vector<long> sumLow = Vector<long>.Zero;
        Vector<long> sumHigh = Vector<long>.Zero;

        ref int basePtr = ref MemoryMarshal.GetReference(dataSpan);
    
        int i = 0;
        for (; i + vectorSize <= totalElements; i += vectorSize)
        {
            Vector<int> v = Unsafe.As<int, Vector<int>>(ref Unsafe.Add(ref basePtr, i));

            Vector.Widen(v, out Vector<long> low, out Vector<long> high);
        
            sumLow += low;
            sumHigh += high;
        }

        long totalSum = Vector.Sum(sumLow) + Vector.Sum(sumHigh);

        for (; i < totalElements; i++)
        {
            totalSum += dataSpan[i];
        }

        return totalSum;
    }
}