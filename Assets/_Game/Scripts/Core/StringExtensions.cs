using System.Text;

namespace SpaceShip.UI
{
    public static class StringExtensions
    {
        #region Class Methods

        public static string ToSnakeCase(this string inputString)
        {
            if (string.IsNullOrEmpty(inputString))
                return inputString;

            var stringBuilder = new StringBuilder();
            stringBuilder.Append(char.ToLower(inputString[0]));

            for (int i = 1; i < inputString.Length; i++)
            {
                char character = inputString[i];
                if (char.IsUpper(character) || (char.IsDigit(character) && i > 1 && !char.IsDigit(inputString[i - 1])))
                    stringBuilder.Append('_');
                stringBuilder.Append(char.ToLower(character));
            }

            return stringBuilder.ToString();
        }

        public static long GetFirstNumberElement(long n)
        {
            long temp;
            do
            {
                temp = n % 10;
                n /= 10;
            } while (n > 0);

            return temp;
        }

        public static string GetStatNameWithValue<T>(this StatType statType, T value)
        {
            var formattedKey = string.Format(GameConst.STAT_KEY, statType.ToString().ToSnakeCase());
            var result = string.Format(I2.Loc.LocalizationManager.GetTranslation(formattedKey), value);
            return result;
        }


        #endregion Class Methods
    }
}