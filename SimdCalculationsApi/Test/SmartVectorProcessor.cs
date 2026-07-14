using System.Numerics;

namespace SimdCalculationsApi.Test;

public class SmartVectorProcessor
{
    private readonly int _optimalBlockSize;

    /*public SmartVectorProcessor()
    {
        long l3SizeInBytes = HardwareInfo.GetL3CacheSize();
        
        // Chcemy zająć maksymalnie 25% pamięci L3 na jeden blok danych
        long targetBudgetInBytes = l3SizeInBytes / 4;

        // Ile elementów typu float (4 bajty) zmieści się w tym budżecie?
        int elementSize = sizeof(float);
        _optimalBlockSize = (int)(targetBudgetInBytes / elementSize);

        // Zapewniamy, że rozmiar bloku jest wielokrotnością Vector<float>.Count, aby pętla SIMD idealnie pasowała
        int vectorCount = Vector<float>.Count;
        _optimalBlockSize = (_optimalBlockSize / vectorCount) * vectorCount;

        // Logowanie diagnostyczne dla chmury:
        Console.WriteLine($"Wykryto L3 Cache: {l3SizeInBytes / (1024 * 1024)} MB");
        Console.WriteLine($"Ustalono optymalny rozmiar bloku: {_optimalBlockSize} elementów float");
    }*/
}