using System.Globalization;

namespace ScrapeBot.Core.Utils
{
    public static class NumberParser
    {
        public static int ParseAbbreviatedNumber(string input)
        {
            input = input.Trim();
            var multiplier = 1m;

            if (input.EndsWith("K", StringComparison.OrdinalIgnoreCase))
            {
                multiplier = 1_000m;
                input = input[..^1];
            }
            else if (input.EndsWith("M", StringComparison.OrdinalIgnoreCase))
            {
                multiplier = 1_000_000m;
                input = input[..^1];
            }
            if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                throw new FormatException($"'{input}' is not a valid rating count.");
            }

            return checked((int)(value * multiplier));
        }


    }
}