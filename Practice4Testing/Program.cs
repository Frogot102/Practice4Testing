using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice4Testing
{
    class Program
    {
        static void Main(string[] args)
        {
            double a, b, c, x;
            bool isValidInput;

            do
            {
                isValidInput = true;
                if (!GetValidDouble("Введите a: ", out a)) isValidInput = false;
                if (!GetValidDouble("Введите b: ", out b)) isValidInput = false;
                if (!GetValidDouble("Введите c: ", out c)) isValidInput = false;
                if (!GetValidDouble("Введите x: ", out x)) isValidInput = false;

                bool inThirdCase = !(x < 5 && b != 0) && !(x >= 5 && c != 0);
                if (inThirdCase && c == -6)
                {
                    Console.WriteLine("Ошибка: c не может быть -6 в третьем случае. Повторите ввод.");
                    isValidInput = false;
                }
            }
            while (!isValidInput);

            double result;
            if (x < 5 && b != 0)
            {
                result = a * Math.Pow(x, 2) + 2 * b * x + 5;
                Console.WriteLine($"Результат: y = {result}");
            }
            else if (x >= 5 && c != 0)
            {
                result = (3 * x - a) / c;
                Console.WriteLine($"Результат: y = {result}");
            }
            else
            {
                result = 10 * x / (c + 6);
                Console.WriteLine($"Результат: y = {result}");
            }
        }

        static bool GetValidDouble(string prompt, out double value)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (double.TryParse(input, out value))
                return true;

            Console.WriteLine("Некорректный ввод! Введите числовое значение.");
            return false;
        }
    }
}
