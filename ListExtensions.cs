using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Содержит расширяющие методы для коллекций.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Вычисляет сумму только четных чисел в списке.
        /// </summary>
        /// <param name="list">Список целых чисел.</param>
        /// <returns>Сумма четных чисел.</returns>
        /// <exception cref="ArgumentNullException">
        /// Выбрасывается, если список равен null.
        /// </exception>
        public static int SumEven(this List<int> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            int sum = 0;

            foreach (int number in list)
            {
                if (number % 2 == 0)
                {
                    sum += number;
                }
            }

            return sum;
        }
    }
}