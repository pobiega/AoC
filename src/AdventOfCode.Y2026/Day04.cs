namespace AdventOfCode.Y2026;

public sealed class Day04 : Solution
{
    public override object Part1(PuzzleInput input)
    {
        return input.Lines.Select(ShortestInstruction).Sum();
    }

    public override object Part2(PuzzleInput input)
    {
        var totalInput = string.Join(string.Empty, input.Lines);
        return ShortestInstruction(totalInput);
    }

    private int ShortestInstruction(string barcode)
    {
        for (var i = 1; i < barcode.Length; i++)
        {
            if (CanRepeat(barcode, i))
            {
                return i;
            }
        }

        return barcode.Length;
    }

    private bool CanRepeat(string barcode, int count)
    {
        var instruction = Enumerable.Repeat('?', count).ToArray();

        for (int i = 0; i < barcode.Length; i++)
        {
            var c = barcode[i];
            if (c == '?')
            {
                continue;
            }

            var instructionIndex = i % count;
            if (instruction[instructionIndex] == '?')
            {
                instruction[instructionIndex] = c;
            }
            else if (instruction[instructionIndex] != c)
            {
                return false;
            }
        }

        return true;
    }
}
