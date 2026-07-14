using System.Runtime.InteropServices;

namespace SimdCalculations.Cpu.Providers;

internal static class WindowsNative
{
    private enum LOGICAL_PROCESSOR_RELATIONSHIP
    {
        RelationProcessorCore = 0,
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SYSTEM_LOGICAL_PROCESSOR_RELATIONSHIP
    {
        public LOGICAL_PROCESSOR_RELATIONSHIP Relationship;
        public uint Size;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetLogicalProcessorInformation(
        LOGICAL_PROCESSOR_RELATIONSHIP relationshipType,
        IntPtr buffer,
        ref uint returnedLength);

    public static int? GetWindowsPhysicalCores()
    {
        try
        {
            uint length = 0;
            GetLogicalProcessorInformation(LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore, IntPtr.Zero,
                ref length);

            if (length == 0) return null;

            IntPtr buffer = Marshal.AllocHGlobal((int)length);
            try
            {
                if (GetLogicalProcessorInformation(LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore, buffer,
                        ref length))
                {
                    int coreCount = 0;
                    int offset = 0;

                    while (offset < length)
                    {
                        var info = Marshal.PtrToStructure<SYSTEM_LOGICAL_PROCESSOR_RELATIONSHIP>(buffer + offset);
                        if (info.Relationship == LOGICAL_PROCESSOR_RELATIONSHIP.RelationProcessorCore)
                        {
                            coreCount++;
                        }

                        offset += (int)info.Size;
                    }

                    return coreCount > 0 ? coreCount : null;
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        catch 
        {
        }
        return null;
    }
}