namespace SimdCalculations.Cpu;

public interface ICpuParallelComputeEngine<T> where T : struct
{
    public void ExecuteParallel(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result,
        OperationType operation);
    void ExecuteParallel(Span<T> left, T scalar, OperationType operation);
    void ExecuteParallel(ReadOnlySpan<int> left, OperationType operation, ref int result);
}