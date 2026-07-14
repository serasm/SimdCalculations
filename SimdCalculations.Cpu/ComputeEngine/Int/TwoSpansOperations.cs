using System.Numerics;

namespace SimdCalculations.Cpu.ComputeEngine.Int;

public partial class IntCpuComputeEngine
{
    public void Execute(int[] left, ReadOnlySpan<int> right, Span<int> result, OperationType operation)
    {
        switch (operation)
        {
            case OperationType.Addition:
                ExecuteAddition(left, right, result);
                break;
            case OperationType.Subtraction:
                ExecuteSubraction(left, right, result);
                break;
            case OperationType.Multiplication:
                ExecuteMultiplication(left, right, result);
                break;
            case OperationType.Division:
                ExecuteDivision(left, right, result);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(operation), operation, null);
        }
    }

    private void ExecuteDivision(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result)
    {
        int vectorSize = Vector<int>.Count;
        int i = 0;

        for (; i < left.Length - vectorSize; i += vectorSize)
        {
            Vector<int> vLeft = new Vector<int>(left.Slice(i, vectorSize));
            Vector<int> vRight = new  Vector<int>(right.Slice(i, vectorSize));
            (vLeft / vRight).CopyTo(result.Slice(i, vectorSize));
        }

        var remainingElementsLeft = left.Length % Vector<int>.Count;
        var remainingElementsRight = right.Length % Vector<int>.Count;

        if (remainingElementsLeft > 0 && remainingElementsRight > 0)
        {
            var startingLastElementLeft = left.Length - remainingElementsLeft;
            var startingLastElementRight = right.Length - remainingElementsRight;
            
            Vector<int> vLeft = new Vector<int>(left.Slice(startingLastElementLeft));
            Vector<int> vRight = new  Vector<int>(right.Slice(startingLastElementRight));
            (vLeft / vRight).CopyTo(result.Slice(startingLastElementLeft));
        }
    }
    
    private void ExecuteMultiplication(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result)
    {
        int vectorSize = Vector<int>.Count;
        int i = 0;

        for (; i < left.Length - vectorSize; i += vectorSize)
        {
            Vector<int> vLeft = new Vector<int>(left.Slice(i, vectorSize));
            Vector<int> vRight = new  Vector<int>(right.Slice(i, vectorSize));
            (vLeft * vRight).CopyTo(result.Slice(i, vectorSize));
        }

        var remainingElementsLeft = left.Length % Vector<int>.Count;
        var remainingElementsRight = right.Length % Vector<int>.Count;

        if (remainingElementsLeft > 0 && remainingElementsRight > 0)
        {
            var startingLastElementLeft = left.Length - remainingElementsLeft;
            var startingLastElementRight = right.Length - remainingElementsRight;
            
            Vector<int> vLeft = new Vector<int>(left.Slice(startingLastElementLeft));
            Vector<int> vRight = new  Vector<int>(right.Slice(startingLastElementRight));
            (vLeft * vRight).CopyTo(result.Slice(startingLastElementLeft));
        }
    }
    
    private void ExecuteAddition(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result)
    {
        int vectorSize = Vector<int>.Count;
        int i = 0;

        for (; i < left.Length - vectorSize; i += vectorSize)
        {
            Vector<int> vLeft = new Vector<int>(left.Slice(i, vectorSize));
            Vector<int> vRight = new  Vector<int>(right.Slice(i, vectorSize));
            (vLeft + vRight).CopyTo(result.Slice(i, vectorSize));
        }

        var remainingElementsLeft = left.Length - i;

        if (remainingElementsLeft > 0)
        {
            Span<int> bufferLeft = stackalloc int[vectorSize];
            left.Slice(i).CopyTo(bufferLeft);
            
            Span<int> bufferRight = stackalloc int[vectorSize];
            right.Slice(i).CopyTo(bufferRight);

            Vector<int> vLeft = new Vector<int>(bufferLeft);
            Vector<int> vRight = new  Vector<int>(bufferRight);
            
            Span<int> bufferResult = stackalloc int[vectorSize];
            (vLeft + vRight).CopyTo(bufferResult);
            
            bufferResult.Slice(0, remainingElementsLeft).CopyTo(result.Slice(i));
        }
    }
    
    private void ExecuteSubraction(ReadOnlySpan<int> left, ReadOnlySpan<int> right, Span<int> result)
    {
        int vectorSize = Vector<int>.Count;
        int i = 0;

        for (; i < left.Length - vectorSize; i += vectorSize)
        {
            Vector<int> vLeft = new Vector<int>(left.Slice(i, vectorSize));
            Vector<int> vRight = new  Vector<int>(right.Slice(i, vectorSize));
            (vLeft - vRight).CopyTo(result.Slice(i, vectorSize));
        }

        var remainingElementsLeft = left.Length % Vector<int>.Count;
        var remainingElementsRight = right.Length % Vector<int>.Count;

        if (remainingElementsLeft > 0 && remainingElementsRight > 0)
        {
            var startingLastElementLeft = left.Length - remainingElementsLeft;
            var startingLastElementRight = right.Length - remainingElementsRight;
            
            Vector<int> vLeft = new Vector<int>(left.Slice(startingLastElementLeft));
            Vector<int> vRight = new  Vector<int>(right.Slice(startingLastElementRight));
            (vLeft - vRight).CopyTo(result.Slice(startingLastElementLeft));
        }
    }
}