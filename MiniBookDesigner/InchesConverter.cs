namespace MiniBookDesigner;

public static class InchesConverter
{
    public static string ToInchesString(double inches, int maxDenominator = 64)
    {
        if (!IsPowerOfTwo(maxDenominator) || maxDenominator < 2)
        {
            throw new ArgumentException("maxDenominator must be a power of 2 (e.g. 2, 4, 8, 16, 32, 64).", nameof(maxDenominator));
        }

        bool negative = inches < 0;
        inches = Math.Abs(inches);

        int wholePart = (int)Math.Floor(inches);
        double fracPart = inches - wholePart;

        // Round fractional part to nearest 1/maxDenominator
        int numerator = (int)Math.Round(fracPart * maxDenominator);

        // Handle rounding up to a whole number (e.g. 0.999... → 1)
        if (numerator == maxDenominator)
        {
            wholePart++;
            numerator = 0;
        }

        string sign = negative ? "-" : string.Empty;

        if (numerator == 0)
        {
            return $"{sign}{wholePart}";
        }

        // Simplify fraction via GCD
        int gcd = EuclideanGcdAlgorithum(numerator, maxDenominator);
        int simplifiedNumerator = numerator / gcd;
        int simplifiedDenominator = maxDenominator / gcd;

        return wholePart == 0
            ? $"{sign}{simplifiedNumerator}/{simplifiedDenominator}"
            : $"{sign}{wholePart} {simplifiedNumerator}/{simplifiedDenominator}";
    }

    private static bool IsPowerOfTwo(int number)
    {
        return number > 0 && (number & (number - 1)) == 0;
    }

    private static int EuclideanGcdAlgorithum(int a, int b)
    {
        return b == 0 ? a : EuclideanGcdAlgorithum(b, a % b);
    }
}
