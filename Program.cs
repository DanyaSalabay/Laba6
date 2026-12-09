using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>
    /// Главный класс программы.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        public static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("Главное меню");
                Console.WriteLine("1. Математические операции");
                Console.WriteLine("2. Расширяющие методы");
                Console.WriteLine("3. Анонимные типы");
                Console.WriteLine("0. Выход");
                Console.WriteLine("");

                int choice = ConsoleHelper.ReadInt("Выберите задание: ");

                switch (choice)
                {
                    case 1:
                        RunMathTask(calc);
                        break;
                    case 2:
                        RunExtensionTask();
                        break;
                    case 3:
                        RunAnonymousTask();
                        break;
                    case 0:
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        /// <summary>
        /// Выполняет задание 1 с математическими операциями.
        /// </summary>
        /// <param name="calc">Экземпляр калькулятора.</param>
        private static void RunMathTask(Calculator calc)
        {
            Console.Clear();
            Console.WriteLine("Задание 1: Математические операции");

            int a = ConsoleHelper.ReadInt
                ("Введите первое число: ");
            int b = ConsoleHelper.ReadInt
                ("Введите второе число: ");

            MathOperation addOp = calc.Add;
            MathOperation subOp = calc.Subtract;
            MathOperation mulOp = calc.Multiply;

            Console.WriteLine($"Сложение: {addOp(a, b)}");
            Console.WriteLine($"Вычитание: {subOp(a, b)}");
            Console.WriteLine($"Умножение: {mulOp(a, b)}");

            Console.WriteLine();
            Console.WriteLine("Расчет через Calculate:");
            Console.WriteLine($"Сложение: " +
                $"{calc.Calculate(a, b, calc.Add)}");
            Console.WriteLine($"Вычитание: " +
                $"{calc.Calculate(a, b, calc.Subtract)}");
            Console.WriteLine($"Умножение: " +
                $"{calc.Calculate(a, b, calc.Multiply)}");

            Console.WriteLine("Нажмите Enter для возврата в меню.");
            Console.ReadLine();
        }

        /// <summary>
        /// Выполняет задание 2 с расширяющими методами.
        /// </summary>
        private static void RunExtensionTask()
        {
            Console.Clear();
            Console.WriteLine("Задание 2: Расширяющие методы");

            string testStr = "А роза упала на лапу Азора";
            Console.WriteLine($"Строка \"{testStr}\" палиндром? " +
                              $"{testStr.IsPalindrome()}");
            
            string testStr2 = "футбол это игра";
            Console.WriteLine($"Строка \"{testStr2}\" палиндром? " +
                              $"{testStr2.IsPalindrome()}");

            List<int> numbers = ConsoleHelper.ReadIntList(
                "Введите числа через пробел: ");
            Console.WriteLine
                ($"Сумма четных чисел: {numbers.SumEven()}");

            Console.WriteLine("Нажмите Enter для возврата в меню.");
            Console.ReadLine();
        }

        /// <summary>
        /// Выполняет задание 3 с анонимными типами.
        /// </summary>
        private static void RunAnonymousTask()
        {
            Console.Clear();
            Console.WriteLine("Задание 3");
            Console.WriteLine("1. Анонимный тип из объекта");
            Console.WriteLine("2. Массив анонимных типов");
            Console.WriteLine("0. Назад");

            int subChoice = ConsoleHelper.ReadInt
                ("Выберите пункт: ");

            switch (subChoice)
            {
                case 1:
                    TaskThreeService.RunPartOne();
                    break;
                case 2:
                    TaskThreeService.RunPartTwo();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}