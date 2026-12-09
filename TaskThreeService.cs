using System;

namespace Lab6
{
    /// <summary>
    /// Сервис для выполнения третьего задания (анонимные типы).
    /// </summary>
    public static class TaskThreeService
    {
        /// <summary>
        /// Выполняет первую часть задания (анонимный тип из объекта).
        /// </summary>
        public static void RunPartOne()
        {
            Console.Clear();
            Console.WriteLine("Задание 3.1: Анонимный тип");

            string title = ConsoleHelper.ReadString
                ("Введите название: ");
            string author = ConsoleHelper.ReadString
                ("Введите автора: ");
            int year = ConsoleHelper.ReadYear
                ("Введите год издания: ");

            Book myBook = new Book(title, author, year);

            // Создаем анонимный тип только с Title и Author
            var bookInfo = new { myBook.Title, myBook.Author };

            Console.WriteLine($"Название: {bookInfo.Title}");
            Console.WriteLine($"Автор: {bookInfo.Author}");

            Console.WriteLine("Нажмите Enter для возврата.");
            Console.ReadLine();
        }

        /// <summary>
        /// Выполняет вторую часть задания (массив анонимных типов).
        /// </summary>
        public static void RunPartTwo()
        {
            Console.Clear();
            Console.WriteLine("Задание 3.2: Массив анонимных типов");

            Random random = new Random();

            // Создаем массив из 5 объектов
            var points = new[]
            {
                new { X = random.Next(1, 100),
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100),
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100),
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100),
                    Y = random.Next(1, 100) },
                new { X = random.Next(1, 100),
                    Y = random.Next(1, 100) }
            };

            int index = 1;
            foreach (var point in points)
            {
                Console.WriteLine($"Точка {index}: " +
                                  $"X = {point.X}, Y = {point.Y}");
                index++;
            }

            Console.WriteLine("Нажмите Enter для возврата.");
            Console.ReadLine();
        }
    }
}