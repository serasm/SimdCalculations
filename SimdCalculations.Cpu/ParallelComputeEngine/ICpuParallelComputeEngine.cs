namespace SimdCalculations.Cpu.ParallelComputeEngine;

public interface ICpuParallelComputeEngine<T> where T : struct
{
    public void ExecuteParallel(int[] left, ReadOnlySpan<int> right, Span<int> result,
        OperationType operation);
    void ExecuteParallel(Span<T> left, T scalar, OperationType operation);
    void ExecuteParallel(int[] left, OperationType operation, ref Int128 result);
}