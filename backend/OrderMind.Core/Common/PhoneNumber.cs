// File: backend/OrderMind.Core/Common/PhoneNumber.cs
// Owner: Mehreen
// Turns any way of writing a Pakistani mobile number into ONE format: 03XXXXXXXXX (11 digits).
//   "+92 300 1234567"  -> "03001234567"
//   "0300-1234567"     -> "03001234567"
//   "923001234567"     -> "03001234567"
//   "3001234567"       -> "03001234567"
// Every phone is cleaned like this before saving AND before searching,
// so the same customer is always found, however the number was typed.

using System.Text;

namespace OrderMind.Core.Common;

public static class PhoneNumber
{
    // Returns the cleaned number, or null if it is not a valid Pakistani mobile number.
    public static string? Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;

        string digits = DigitsOnly(input);

        if (digits.StartsWith("0092"))
            digits = digits.Substring(4);                 // 0092 300 1234567
        else if (digits.StartsWith("92") && digits.Length == 12)
            digits = digits.Substring(2);                 // 92 300 1234567

        if (digits.Length == 10 && digits[0] == '3')
            digits = "0" + digits;                        // 300 1234567

        bool isMobile = digits.Length == 11 && digits.StartsWith("03");
        return isMobile ? digits : null;
    }

    // "0300-12" -> "030012"  (used for partial phone search)
    public static string DigitsOnly(string input)
    {
        var builder = new StringBuilder();
        foreach (char c in input)
        {
            if (char.IsAsciiDigit(c))
                builder.Append(c);
        }
        return builder.ToString();
    }
}
