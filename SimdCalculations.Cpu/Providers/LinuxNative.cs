namespace SimdCalculations.Cpu.Providers;

internal static class LinuxNative
{
    private static string DIRECTORY_PATH = "/sys/devices/system/cpu/";
    
    public static int? GetLinuxPhysicalCores()
    {
        try
        {
            if (Directory.Exists(DIRECTORY_PATH))
            {
                var coreIds = Directory.GetFiles(DIRECTORY_PATH, "cpu[0-9]*")
                    .Select(dir =>
                    {
                        string path = Path.Combine(dir, "topology", "core_id");
                        return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
                    })
                    .Where(x => x != null)
                    .Distinct()
                    .Count();

                return coreIds > 0 ? coreIds : null;
            }
        }
        catch
        {
        }
        return null;
    }
}