using System.Text.RegularExpressions;

namespace VehicleInspection.StringExtension
{
    public static class StringExtension
    {
        /// <summary>
        /// This method is used to remove the multiple spaces in the middle of the string
        /// </summary>
        /// <param name="str">String to be trimmed</param>
        /// <returns>Return the trimmed string</returns>
        public static string TrimMidSpaces(this string str)
        {
            if (!string.IsNullOrEmpty(str) && str.Trim().Length > 0)
                return Regex.Replace(str.Trim(), @"\s+", " ");

            return str;
        }

        /// <summary>
        /// This method is used to change the first letter of a string to upper case
        /// </summary>
        /// <param name="str">String to be changed</param>
        /// <returns>Return the updated string</returns>
        public static string CapitalizeFirstLetter(this string str)
        {
            if (string.IsNullOrEmpty(str) || str.Length == 0)
                return str;
            else if (str.Length == 1)
                return char.ToUpper(str[0]).ToString();
            else
                return char.ToUpper(str[0]) + str.Substring(1);
        }
    }
}