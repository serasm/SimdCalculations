using SimdCalculations.Cpu.Providers;

namespace SimdCalculations.Cpu.ParallelComputeEngine.Int;

public partial class IntCpuParallelComputeEngine : ICpuParallelComputeEngine<int>
{
    public readonly int _numBlocks;
    public readonly ParallelOptions _parallelOptions;
    
    public IntCpuParallelComputeEngine()
    {
        _numBlocks = HardwareProvider.GetOptimalCoreCount();

        _parallelOptions = new ParallelOptions()
        {
            MaxDegreeOfParallelism = HardwareProvider.GetOptimalCoreCount()
        };
    }
}