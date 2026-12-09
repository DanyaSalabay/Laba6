using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Вспомогательный класс для безопасного ввода с консоли.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Запрашивает у пользователя строку с проверкой на пустоту.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <returns>Непустая строка.</returns>
        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine
                    ("Ошибка: строка не может быть пустой.");
            }
        }

        /// <summary>
        /// Запрашивает у пользователя целое число с проверкой.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <returns>Введенное целое число.</returns>
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    return result;
                }

                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        /// <summary>
        /// Запрашивает год издания с проверкой диапазона.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <returns>Корректный год.</returns>
        public static int ReadYear(string prompt)
        {
            while (true)
            {
                int year = ReadInt(prompt);
                int currentYear = DateTime.Now.Year;

                if (year >= 1 && year <= currentYear)
                {
                    return year;
                }

                Console.WriteLine($"Ошибка: год должен быть от 1 " +
                                  $"до {currentYear}.");
            }
        }

        /// <summary>
        /// Запрашивает у пользователя список чисел через пробел.
        /// </summary>
        /// <param name="prompt">Текст приглашения ко вводу.</param>
        /// <returns>Список целых чисел.</returns>
        public static List<int> ReadIntList(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine
                        ("Ошибка: строка не может быть пустой.");
                    continue;
                }

                string[] parts = input.Split(' ',
                    StringSplitOptions.RemoveEmptyEntries);
                List<int> numbers = new List<int>();
                bool isValid = true;

                foreach (string part in parts)
                {
                    if (int.TryParse(part.Trim(), out int num))
                    {
                        numbers.Add(num);
                    }
                    else
                    {
                        Console.WriteLine
                            ($"Ошибка: '{part}' не число.");
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    return numbers;
                }
            }
        }
    }
}