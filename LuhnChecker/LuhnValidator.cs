namespace LuhnChecker
{
    /// <summary>
    /// Provides methods for validating numeric identifiers using the Luhn checksum algorithm.
    /// </summary>
    public static class LuhnValidator
    {
        /// <summary>
        /// Determines whether a numeric identifier passes the Luhn checksum validation.
        /// </summary>
        /// <param name="cardNumber">
        /// The identifier to validate. ASCII whitespace and spaces are ignored.
        /// </param>
        /// <returns>
        /// <see langword="true"/> when the identifier contains at least one digit,
        /// consists only of digits after whitespace is removed, and passes the Luhn checksum;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        /// <remarks>
        /// This method validates the checksum only. It does not verify that the identifier
        /// belongs to a recognized card issuer or represents a real card number.
        /// </remarks>
        /// <example>
        /// <code>
        /// bool isValid = LuhnValidator.IsValid("7992 7398 713");
        /// </code>
        /// </example>
        public static bool IsValid(string cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                return false;
            }

            var digits = new char[cardNumber.Length];
            var digitCount = 0;

            foreach (var character in cardNumber)
            {
                if (char.IsWhiteSpace(character))
                {
                    continue;
                }

                if (character is < '0' or > '9')
                {
                    return false;
                }

                digits[digitCount++] = character;
            }

            if (digitCount == 0)
            {
                return false;
            }

            var sum = 0;
            var doubleDigit = false;

            for (var i = digitCount - 1; i >= 0; i--)
            {
                var digit = digits[i] - '0';

                if (doubleDigit)
                {
                    digit *= 2;
                    if (digit > 9)
                    {
                        digit -= 9;
                    }
                }

                sum += digit;
                doubleDigit = !doubleDigit;
            }

            return sum % 10 == 0;
        }
    }
}
