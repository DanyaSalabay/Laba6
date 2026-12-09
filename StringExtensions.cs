using System;
using System.Text;

namespace Lab6
{
    /// <summary>
    /// Содержит расширяющие методы для типа string.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// Игнорирует пробелы и регистр.
        /// </summary>
        /// <param name="str">Проверяемая строка.</param>
        /// <returns>True, если строка является палиндромом.</returns>
        /// <exception cref="ArgumentNullException">
        /// Выбрасывается, если строка равна null.
        /// </exception>
        public static bool IsPalindrome(this string str)
        {
            if (str == null)
            {
                throw new ArgumentNullException(nameof(str));
            }

            // Очищаем строку от пробелов и приводим к нижнему регистру
            StringBuilder cleaned = new StringBuilder();
            foreach (char c in str)
            {
                if (!char.IsWhiteSpace(c))
                {
                    cleaned.Append(char.ToLower(c));
                }
            }

            string cleanStr = cleaned.ToString();

            if (cleanStr.Length <= 1)
            {
                return true;
            }

            int left = 0;
            int right = cleanStr.Length - 1;

            while (left < right)
            {
                if (cleanStr[left] != cleanStr[right])
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }
    }
}