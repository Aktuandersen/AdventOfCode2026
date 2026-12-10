using System.Collections.Immutable;
using System.Text;

namespace AdventOfCode2026.Solutions;

public class Day08 : Problem
{
    private readonly string _seed;
    private readonly int _passwordStart;
    private readonly int _passwordLength;

    public Day08()
    {
        ImmutableList<string> lines = [.. File.ReadAllLines(GetInputPath())];

        _seed = GetInputValue(lines[0]);
        _passwordStart = int.Parse(GetInputValue(lines[1]));
        _passwordLength = int.Parse(GetInputValue(lines[2]));
    }

    private static string GetInputValue(string inputLine) => inputLine.Split(": ")[1];

    public override string Solve1()
    {
        StringBuilder longPassword = new(_seed);

        int n = 1;
        while (longPassword.Length < _passwordStart + _passwordLength)
        {
            string toAppend = string.Concat(longPassword.ToString().Substring(n - 1, n).Reverse());
            longPassword.Append(toAppend);
            n++;
        }

        return longPassword.ToString().Substring(_passwordStart - 1, _passwordLength);
    }

    public override string Solve2()
    {
        long actualPassWordStart = _passwordStart + 100_000_000_000_000;

        IEnumerable<char> passwordCharacters = Enumerable.Range(0, _passwordLength)
            .Select(i => GetLongPasswordCharacter(actualPassWordStart + i));

        return string.Concat(passwordCharacters);
    }

    public char GetLongPasswordCharacter(long characterPosition)
    {
        if (characterPosition <= _seed.Length)
            return _seed[(int)characterPosition - 1];

        long iterationNumber = GetIterationNumber(characterPosition);

        long iterationStartingPosition = _seed.Length + iterationNumber * (iterationNumber - 1) / 2 + 1;
        long iterationStartingPositionPointer = 2 * iterationNumber - 1;

        long nextCharacterPositionPointer = iterationStartingPositionPointer - (characterPosition - iterationStartingPosition);

        return GetLongPasswordCharacter(nextCharacterPositionPointer);
    }

    public int GetIterationNumber(long characterNumber) =>
        (int)Math.Ceiling((1 + Math.Sqrt(1 + 8 * (characterNumber - _seed.Length))) / 2) - 1;
}
