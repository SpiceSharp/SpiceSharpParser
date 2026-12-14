namespace SpiceSharpParser.Common
{
    internal static class BehavioralMultiplicity
    {
        public static string Apply(string expression, string divisor, string multiplier = null)
        {
            // Each operand can be a sum or conditional with lower precedence than / or *.
            if (!string.IsNullOrEmpty(divisor))
            {
                expression = $"({expression}) / ({divisor})";
            }

            if (!string.IsNullOrEmpty(multiplier))
            {
                expression = $"({expression}) * ({multiplier})";
            }

            return expression;
        }
    }
}
