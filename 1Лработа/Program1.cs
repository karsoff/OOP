
using System;
using System.Globalization;

namespace app
{
    public class Firstlab
    {
        static void Main()
        {
            Firstpoint();
            Secondpoint();
            Thirdpoint();
            Fourthpoint();
            Fifthpoint();
            Sixthpoint();

            Console.WriteLine("\nПрактическая работа завершена.");
            Console.ReadKey();
        }

        static bool ReadMN(out decimal m, out decimal n)
        {
            Console.Write("Введите значение m: ");
            bool first = decimal.TryParse(Console.ReadLine(), out m);

            Console.Write("Введите значение n: ");
            bool second = decimal.TryParse(Console.ReadLine(), out n);

            if (!first || !second)
            {
                Console.WriteLine("Неверно введен тип данных!");
                return false;
            }

            return true;
        }

        static void Firstpoint()
        {
            Console.WriteLine("\nПервая задача, пункт 1");

            if (ReadMN(out decimal m, out decimal n))
            {
                decimal result = n++ * m;

                Console.WriteLine("Результат: " + result);
                Console.WriteLine("m = {0}, n = {1}", m, n);
            }
        }

        static void Secondpoint()
        {
            Console.WriteLine("\nПервая задача, пункт 2");

            if (ReadMN(out decimal m, out decimal n))
            {
                bool result = n++ < m;

                Console.WriteLine("Результат: " + result);
                Console.WriteLine("m = {0}, n = {1}", m, n);
            }
        }

        static void Thirdpoint()
        {
            Console.WriteLine("\nПервая задача, пункт 3");

            if (ReadMN(out decimal m, out decimal n))
            {
                bool result = --m > n;

                Console.WriteLine("Результат: " + result);
                Console.WriteLine("m = {0}, n = {1}", m, n);
            }
        }

        static void Fourthpoint()
        {
            Console.WriteLine("\nПервая задача, пункт 4");

            Console.Write("Введите значение x: ");

            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                CultureInfo.CurrentCulture, out double x))
            {
                Console.WriteLine("Неверно введен тип данных!");
                return;
            }

            double value = x - Math.Pow(x, 2) + Math.Pow(x, 5);

            double result = Math.Sign(value) *
                            Math.Pow(Math.Abs(value), 1.0 / 3.0);

            Console.WriteLine("Результат: " + result);
        }

        static void Fifthpoint()
        {
            Console.WriteLine("\nВторая задача");

            Console.Write("Введите координату X: ");

            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                CultureInfo.CurrentCulture, out double x1))
            {
                Console.WriteLine("Неверно введена координата X!");
                return;
            }

            Console.Write("Введите координату Y: ");

            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float,
                CultureInfo.CurrentCulture, out double y1))
            {
                Console.WriteLine("Неверно введена координата Y!");
                return;
            }

            bool result = x1 * x1 + y1 * y1 <= 1;

            Console.WriteLine("Точка принадлежит закрашенной области: " + result);
        }

        static void Sixthpoint()
        {
            Console.WriteLine("\nТретья задача");

            double a = 1000;
            double b = 0.0001;

            // Вычисление с типом double
            double first = Math.Pow(a - b, 3);
            double second = Math.Pow(a, 3);

            double numerator = first - second;
            double denominator = 3 * a * Math.Pow(b, 2)
                               - Math.Pow(b, 3)
                               - 3 * Math.Pow(a, 2) * b;

            if (denominator == 0)
            {
                Console.WriteLine("Нельзя вычислить выражение для double!");
            }
            else
            {
                double resultDouble = numerator / denominator;
                Console.WriteLine("Результат double: " + resultDouble);
            }

            // Вычисление с типом float
            float af = (float)a;
            float bf = (float)b;

            float firstFloat = (float)Math.Pow(af - bf, 3);
            float secondFloat = (float)Math.Pow(af, 3);

            float numeratorFloat = firstFloat - secondFloat;

            float denominatorFloat = 3 * af * bf * bf
                                   - bf * bf * bf
                                   - 3 * af * af * bf;

            if (denominatorFloat == 0)
            {
                Console.WriteLine("Нельзя вычислить выражение для float!");
            }
            else
            {
                float resultFloat = numeratorFloat / denominatorFloat;
                Console.WriteLine("Результат float: " + resultFloat);
            }
        }
    }
}
