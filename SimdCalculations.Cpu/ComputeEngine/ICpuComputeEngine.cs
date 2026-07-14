namespace SimdCalculations.Cpu;

public interface ICpuComputeEngine<T> where T : struct
{
    public void Execute(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result,
        OperationType operation);
    void Execute(ReadOnlySpan<int> left, OperationType operation, ref int result);
}