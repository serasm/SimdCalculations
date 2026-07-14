using System.Runtime.InteropServices;

namespace SimdCalculations.Cpu.Providers;

public class HardwareProvider
{
    private static readonly int OptimalCoreCount = CalculateOptimalCoreCount();

    public static int GetOptimalCoreCount() => OptimalCoreCount;

    private static int CalculateOptimalCoreCount()
    {
        int dotnetLogicalLimit = Environment.ProcessorCount;

        int? physicalCores = GetPhysicalCoreCountFromOs();

        return physicalCores.HasValue ? Math.Min(dotnetLogicalLimit, physicalCores.Value) : dotnetLogicalLimit;
    }

    private static int? GetPhysicalCoreCountFromOs()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return WindowsNative.GetWindowsPhysicalCores();
        }
        if(RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return LinuxNative.GetLinuxPhysicalCores();
        }
        
        return null;
    }
}