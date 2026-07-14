namespace SimdCalculationsApi.Test;

public class PhysicalCoresRestrictions
{
    /*public void Example_One()
    {
        var options = new ParallelOptions 
        { 
            // Zamiast Environment.ProcessorCount (24), bierzemy połowę (12 rdzeni fizycznych)
            MaxDegreeOfParallelism = Environment.ProcessorCount / 2 
        };

        Parallel.For(0, numBlocks, options, blockIdx => {
            // Tutaj Twój kod SIMD
        });
    }

    public void Example_Two()
    {
        var options = new ParallelOptions 
        { 
            MaxDegreeOfParallelism = ProcessorTopology.GetPhysicalCoreCount() 
            
            // Wymaga NuGet: BenchmarkDotNet
            int physicalCores = BenchmarkDotNet.Portability.Cpu.CpuInfo.GetCpuInfo().PhysicalCoreCount ?? Environment.ProcessorCount;
        };
    }

    public void Example_Three()
    {
        var options = new ParallelOptions 
        { 
            MaxDegreeOfParallelism = DockerAwareProcessor.GetOptimalSlotCount() 
        };
    }*/
}