namespace AdventOfCode2026.Solutions;

public class Day04 : Problem
{
    private static readonly char _wildCard = '?';

    public override string Solve1() => _input.Sum(GetMinimumInstructionCount).ToString();

    public override string Solve2()
    {
        string longBarcode = string.Concat(_input);
        return GetMinimumInstructionCount(longBarcode).ToString();
    }

    private static int GetMinimumInstructionCount(string barcode)
    {
        for (int i = 1; i < barcode.Length; i++)
        {
            if (IsValidInstruction(barcode, barcode[..i]))
                return i;
        }

        return barcode.Length;
    }

    private static bool IsValidInstruction(string barcode, string instruction)
    {
        List<char> instructionCharacters = [.. instruction];

        for (int i = 0; i < barcode.Length; i++)
        {
            int cycleIndex = i % instruction.Length;

            if (instructionCharacters[cycleIndex] == _wildCard)
                instructionCharacters[cycleIndex] = barcode[i];

            if (barcode[i] != _wildCard && barcode[i] != instructionCharacters[cycleIndex])
                return false;
        }

        return true;
    }
}
