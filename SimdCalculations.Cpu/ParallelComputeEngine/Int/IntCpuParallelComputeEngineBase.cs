using SimdCalculations.Cpu.Providers;

namespace SimdCalculations.Cpu.ParallelComputeEngine.Int;

public partial class IntCpuParallelComputeEngine : ICpuParallelComputeEngine<int>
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
}