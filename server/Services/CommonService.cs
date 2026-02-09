using System.Globalization;

namespace ExpenseTracker.Service
{
    public static class CommonService
    {
        private static readonly CultureInfo UsCulture = new CultureInfo("en-US");

        public static string GetCurrencyVal(int val)
        {
            try
            {
                var culture = (CultureInfo)UsCulture.Clone();
                if (val < 0)
                {
                    culture.NumberFormat.CurrencyNegativePattern = 1;
                }
                string formattedValue = val.ToString("C0", culture);
                return formattedValue;
            }
            catch
            {
                return "$0";
            }
        }

        public static string GetNumberVal(int val)
        {
            try
            {
                return val.ToString("0,0", UsCulture);
            }
            catch
            {
                return "0";
            }
        }

        public static bool IsValidAmount(double? amount)
        {
            return amount.HasValue && amount.Value > 0 && amount.Value <= int.MaxValue;
        }

        public static bool IsValidDescription(string? description)
        {
            return description == null || description.Length <= 500;
        }

        public static string SanitizeInput(string? input, int maxLength = 500)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            input = input.Trim();
            if (input.Length > maxLength)
                input = input.Substring(0, maxLength);

            return input;
        }
    }
}
