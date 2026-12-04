using System.Text;

namespace AdventOfCode2026.Solutions;

public class Day04 : Problem
{
    private static readonly char _wildCard = '?';
    private readonly IEnumerable<string> _barCodes;
    public Day04()
    {
        _barCodes = File.ReadAllLines(GetInputPath());
    }

    public override int Solve1()
    {
        int count = 0;
        foreach (string barCode in _barCodes)
        {
            count += GetMinimumInstruction(barCode).Count();
        }

        return count;// _barCodes.Sum(GetMinimumInstructionCount);
    }

    public override int Solve2()
    {
        Console.WriteLine(GetLongBarCode());
        return 0;
    }

    private string GetLongBarCode()
    {
        StringBuilder longBarCode = new();
        foreach (string barCode in _barCodes)
        {
            longBarCode.Append(barCode);
        }

        return longBarCode.ToString();
    }

    private static string GetMinimumInstruction(string barCode)
    {
        if (barCode.All(c => c == _wildCard))
            return "?";

        IEnumerable<char> barCodeColors = barCode.Where(c => c != _wildCard).Distinct();

        foreach (char barCodeColor in barCodeColors)
        {
            if (IsCorrectInstruction(barCode, $"{barCodeColor}"))
                return $"{barCodeColor}";
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                if (IsCorrectInstruction(barCode, $"{color1}{color2}"))
                    return $"{color1}{color2}";
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                    if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}"))
                        return $"{color1}{color2}{color3}";
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                {
                    foreach (char color4 in barCodeColors)
                        if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}{color4}"))
                            return $"{color1}{color2}{color3}{color4}";
                }
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                {
                    foreach (char color4 in barCodeColors)
                    {
                        foreach (char color5 in barCodeColors)
                            if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}{color4}{color5}"))
                                return $"{color1}{color2}{color3}{color4}{color5}";
                    }
                }
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                {
                    foreach (char color4 in barCodeColors)
                    {
                        foreach (char color5 in barCodeColors)
                        {
                            foreach (char color6 in barCodeColors)
                                if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}{color4}{color5}{color6}"))
                                    return $"{color1}{color2}{color3}{color4}{color5}{color6}";
                        }
                    }
                }
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                {
                    foreach (char color4 in barCodeColors)
                    {
                        foreach (char color5 in barCodeColors)
                        {
                            foreach (char color6 in barCodeColors)
                            {
                                foreach (char color7 in barCodeColors)
                                    if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}{color4}{color5}{color6}{color7}"))
                                        return $"{color1}{color2}{color3}{color4}{color5}{color6}{color7}";
                            }
                        }
                    }
                }
            }
        }

        foreach (char color1 in barCodeColors)
        {
            foreach (char color2 in barCodeColors)
            {
                foreach (char color3 in barCodeColors)
                {
                    foreach (char color4 in barCodeColors)
                    {
                        foreach (char color5 in barCodeColors)
                        {
                            foreach (char color6 in barCodeColors)
                            {
                                foreach (char color7 in barCodeColors)
                                {
                                    foreach (char color8 in barCodeColors)
                                        if (IsCorrectInstruction(barCode, $"{color1}{color2}{color3}{color4}{color5}{color6}{color7}{color8}"))
                                            return $"{color1}{color2}{color3}{color4}{color5}{color6}{color7}{color8}";
                                }
                            }
                        }
                    }
                }
            }
        }

        return "Not Found";
    }

    private static bool IsCorrectInstruction(string barCode, string instruction)
    {
        for (int i = 0; i < barCode.Length; i++)
        {
            if (barCode[i] != _wildCard && barCode[i] != instruction[i % instruction.Length])
                return false;
        }

        return true;
    }
}
