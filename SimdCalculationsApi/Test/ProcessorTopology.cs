namespace SimdCalculationsApi.Test;

using System;
using System.Diagnostics;
using System.Linq;
//using System.Management; // Dla Windows (wymaga NuGet)
using System.Runtime.InteropServices;

public static class ProcessorTopology
{
    /*public static int GetPhysicalCoreCount()
    {
        // Fallback na wypadek, gdybyśmy nie mogli odpytać OS
        int fallback = Environment.ProcessorCount;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            try
            {
                // Linux przechowuje unikalne identyfikatory rdzeni w core_id
                var coreIds = Directory.GetFiles("/sys/devices/system/cpu/", "cpu[0-9]*")
                    .Select(dir => {
                        string path = Path.Combine(dir, "topology", "core_id");
                        return File.Exists(path) ? File.ReadAllText(path).Trim() : dir;
                    });
                
                int count = coreIds.Distinct().Count();
                return count > 0 ? count : fallback;
            }
            catch { return fallback; }
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            try
            {
                // Na Windows najbezpieczniej użyć CoreCount z Win32_Processor
                int coreCount = 0;
                using (var searcher = new ManagementObjectSearcher("Select NumberOfCores from Win32_Processor"))
                {
                    foreach (var item in searcher.Get())
                    {
                        coreCount += Convert.ToInt32(item["NumberOfCores"]);
                    }
                }
                return coreCount > 0 ? coreCount : fallback;
            }
            catch { return fallback; }
        }

        return fallback;
    }*/
}