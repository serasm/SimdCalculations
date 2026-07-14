using System.Numerics;

namespace SimdCalculationsApi.Test;

public class Vectors
{
    public void VectorMultiplier(ReadOnlySpan<float> input, Span<float> output, float scalar)
    {
        int simdLength = Vector<float>.Count;
        int i = 0;

        // Tworzymy wektor wypełniony jedną wartością (skalarem)
        Vector<float> scalarVector = new Vector<float>(scalar);

        // Główna pętla - przetwarzanie SIMD
        for (; i <= input.Length - simdLength; i += simdLength)
        {
            // Ładowanie danych bezpośrednio z pamięci do rejestru SIMD
            Vector<float> current = new Vector<float>(input.Slice(i, simdLength));
        
            // Operacja wektorowa (np. mnożenie 8 lub 16 elementów na raz)
            Vector<float> result = current * scalarVector;
        
            // Zapis z rejestru z powrotem do pamięci
            result.CopyTo(output.Slice(i));
        }

        // Pętla sprzątająca (Tail Cleanup) - dla końcówki danych, która nie mieści się w wektorze
        for (; i < input.Length; i++)
        {
            output[i] = input[i] * scalar;
        }
    }
}