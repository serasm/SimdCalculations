using System.Numerics;

namespace SimdCalculationsApi.Test;

/// <summary>
/// Tablica od razu trafia do Pinned Object Heap, co zapobiega jej fragmentacji i ułatwia pracę L3
/// float[] data = GC.AllocateArray<float>(100_000_000, pinned: true);
/// </summary>

public class CacheBlocking
{
    public void ProcessHugeArrayWithBlocking(float[] hugeArray)
    {
        // Twój Ryzen 5900X ma 64MB L3, ale pamiętaj, że inne aplikacje też z niej korzystają.
        // Bezpieczny rozmiar bloku to np. 8 Megabajtów (8 MB / 4 bajty dla float = 2 000 000 elementów).
        int blockSize = 2_000_000; 
        int totalLength = hugeArray.Length;
        int simdLength = Vector<float>.Count;

        // 1. Pętla zewnętrzna: Dzielimy całe 400 MB danych na kafelki po ~8 MB
        for (int blockStart = 0; blockStart < totalLength; blockStart += blockSize)
        {
            int blockEnd = Math.Min(blockStart + blockSize, totalLength);
        
            // Tworzymy Span dla bieżącego kafelka, który idealnie mieści się w L3
            Span<float> blockSpan = hugeArray.AsSpan(blockStart, blockEnd - blockStart);

            // 2. Pętla wewnętrzna: Tutaj robimy szybkie operacje SIMD na danych siedzących w L3
            int i = 0;
            for (; i <= blockSpan.Length - simdLength; i += simdLength)
            {
                Vector<float> current = new Vector<float>(blockSpan.Slice(i, simdLength));
            
                // Wykonujemy serię skomplikowanych operacji (dane nie opuszczają rejestrów i L3)
                Vector<float> result = Vector.SquareRoot(current * current + Vector<float>.One);
            
                result.CopyTo(blockSpan.Slice(i));
            }

            // Końcówka kafelka (tail cleanup)
            for (; i < blockSpan.Length; i++)
            {
                blockSpan[i] = MathF.Sqrt(blockSpan[i] * blockSpan[i] + 1.0f);
            }
        }
    }
}