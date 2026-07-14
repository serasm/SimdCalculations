namespace SimdCalculations.Cpu.ComputeEngine;

public interface ICpuComputeEngine<T> where T : struct
{
    public void Execute(int[] left, ReadOnlySpan<int> right, Span<int> result,
        OperationType operation);
    void Execute(int[] left, OperationType operation, ref Int128 result);
}