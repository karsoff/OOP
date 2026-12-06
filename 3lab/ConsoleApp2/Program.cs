
using System;

class lab3
{
    static double Func(double x)
    {
        double y = 0.25 * Math.Log((1 + x) / (1 - x))
                 + 0.5 * Math.Atan(x);

        return y;
    }

    static double Summ(double x, int n)
    {
        double s = Math.Pow(x, 4 * n + 1) / (4 * n + 1);

        return s;
    }

    static void Main()
    {
        double a = 0.1;
        double b = 0.8;
        double e = 0.0001;
        int n = 3;
        int k = 10;

        double h = (b - a) / (k - 1);

        Console.WriteLine("Вычисление функции");
        Console.WriteLine("X\t\tSN\t\tSE\t\tY");

        for (int j = 0; j < k; j++)
        {
            double x = a + j * h;

            // Вычисление суммы для заданного n
            double SN = 0;

            for (int i = 0; i <= n; i++)
            {
                SN += Summ(x, i);
            }

            // Вычисление суммы для заданной точности
            double SE = 0;
            double term;
            int i1 = 0;

            do
            {
                term = Summ(x, i1);
                SE += term;
                i1++;
            }
            while (Math.Abs(term) >= e);

            // Точное значение функции
            double Y = Func(x);

            Console.WriteLine("{0:F4}\t{1:F6}\t{2:F6}\t{3:F6}",
                x, SN, SE, Y);
        }

        Console.WriteLine("\nВычисления завершены.");
        Console.ReadKey();
    }
}
