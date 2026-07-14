using System.Numerics;

namespace SimdCalculationsApi.Test;

public class ProcessData
{
    /*public void ProcessDataParallelAndSimd(float[] data)
    {
        // Korzystamy z obliczonego wcześniej, bezpiecznego rozmiaru bloku
        int blockSize = _optimalBlockSize; 
        int totalLength = data.Length;

        // Obliczamy ile kafelków musimy przetworzyć
        int numBlocks = (totalLength + blockSize - 1) / blockSize;

        // Rozdzielamy kafelki na wszystkie dostępne rdzenie procesora w chmurze
        Parallel.For(0, numBlocks, blockIdx =>
        {
            int startIdx = blockIdx * blockSize;
            int endIdx = Math.Min(startIdx + blockSize, totalLength);
        
            Span<float> blockSpan = data.AsSpan(startIdx, endIdx - startIdx);
            int simdLength = Vector<float>.Count;

            int i = 0;
            // Pętla SIMD - każdy rdzeń przetwarza swój własny "kafelek" siedzący w jego sekcji L3
            for (; i <= blockSpan.Length - simdLength; i += simdLength)
            {
                Vector<float> current = new Vector<float>(blockSpan.Slice(i, simdLength));
                Vector<float> result = Vector.SquareRoot(current * current + Vector<float>.One);
                result.CopyTo(blockSpan.Slice(i));
            }

            // Czyszczenie ogona
            for (; i < blockSpan.Length; i++)
            {
                blockSpan[i] = MathF.Sqrt(blockSpan[i] * blockSpan[i] + 1.0f);
            }
        });
    }*/
}