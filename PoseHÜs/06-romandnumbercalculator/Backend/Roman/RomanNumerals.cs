/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1xHIF
*--------------------------------------------------------------
*              Musterlösung
*--------------------------------------------------------------
* Description: RomanNumerals
*--------------------------------------------------------------
*/

using System.Text;

namespace RomanNumberServer.Roman;

public class RomanNumerals : IRomanNumerals
{
    private static readonly Dictionary<char, int> RomanValues = new()
    {
        { 'I', 1 },
        { 'V', 5 },
        { 'X', 10 },
        { 'L', 50 },
        { 'C', 100 },
        { 'D', 500 },
        { 'M', 1000 }
    };

    public int ConvertFromRomanLiteral(string roman)
    {
        if (string.IsNullOrWhiteSpace(roman))
        {
            throw new ArgumentException("Input cannot be null or empty.");
        }

        roman = roman.ToUpper();
        int total = 0;

        for (int i = 0; i < roman.Length; i++)
        {
            if (!RomanValues.ContainsKey(roman[i]))
            {
                throw new ArgumentException("Invalid Roman numeral character.");
            }

            int current = RomanValues[roman[i]];
            int next = i + 1 < roman.Length ? RomanValues[roman[i + 1]] : 0;
            
            if (current < next)
            {
                total -= current;
            }
            else
            {
                total += current;
            }
        }

        return total;
    }

    public string ConvertToRomanLiteral(int number)
    {
        if (number <= 0 || number > 3999)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Value must be between 1 and 3999.");
        }

        var sb = new StringBuilder();

        (int value, string symbol)[] map =
        {
            (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
            (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
            (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
        };

        foreach (var (value, symbol) in map)
        {
            while (number >= value)
            {
                sb.Append(symbol);
                number -= value;
            }
        }

        return sb.ToString();
    }
}
