namespace AdventOfCode2026.Solutions;

public class Day04 : Problem
{
    private static readonly char _wildCard = '?';
    private readonly IEnumerable<string> _barCodes;
    public Day04()
    {
        _barCodes = File.ReadAllLines(GetInputPath());
    }

    public override int Solve1() => _barCodes.Sum(GetMinimumInstructionCount);

    public override int Solve2()
    {
        string longBarCode = string.Concat(_barCodes);
        return GetMinimumInstructionCount(longBarCode);
    }

    private static int GetMinimumInstructionCount(string barCode)
    {
        for (int i = 1; i < barCode.Length; i++)
        {
            if (IsValidInstruction(barCode, barCode[..i]))
                return i;
        }

        return barCode.Length;
    }

    private static bool IsValidInstruction(string barCode, string instruction)
    {
        List<char> instructionCharacters = [.. instruction];

        for (int i = 0; i < barCode.Length; i++)
        {
            int cycleIndex = i % instruction.Length;

            if (instructionCharacters[cycleIndex] == _wildCard)
                instructionCharacters[cycleIndex] = barCode[i];

            if (barCode[i] != _wildCard && barCode[i] != instructionCharacters[cycleIndex])
                return false;
        }

        return true;
    }
}
