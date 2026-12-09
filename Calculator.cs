using System;

namespace Lab6
{
    /// <summary>
    /// Класс, содержащий логику математических операций и
    /// метод для их выполнения через делегат.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Выполняет математическую операцию, переданную в виде
        /// делегата.
        /// </summary>
        /// <param name="a">Первое целое число.</param>
        /// <param name="b">Второе целое число.</param>
        /// <param name="op">Делегат математической операции.</param>
        /// <returns>Результат операции.</returns>
        /// <exception cref="ArgumentNullException">
        /// Выбрасывается, если делегат равен null.
        /// </exception>
        public int Calculate(int a, int b, MathOperation op)
        {
            if (op == null)
            {
                throw new ArgumentNullException(nameof(op));
            }

            return op(a, b);
        }

        /// <summary>
        /// Складывает два целых числа.
        /// </summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <returns>Сумма чисел.</returns>
        public int Add(int a, int b)
        {
            return a + b;
        }

        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность чисел.</returns>
        public int Subtract(int a, int b)
        {
            return a - b;
        }

        /// <summary>
        /// Умножает два целых числа.
        /// </summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение чисел.</returns>
        public int Multiply(int a, int b)
        {
            return a * b;
        }
    }
}