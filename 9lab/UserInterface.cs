using System;

namespace PracticalWork9
{
    public static class UserInterface
    {
        public static int ReadInt(string message)
        {
            int number;
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out number))
                Console.Write("Ошибка! Введите целое число: ");

            return number;
        }

        public static int ReadNonNegativeInt(string message)
        {
            int number = ReadInt(message);

            while (number < 0)
            {
                Console.Write("Число не может быть отрицательным. Повторите ввод: ");
                while (!int.TryParse(Console.ReadLine(), out number))
                    Console.Write("Ошибка! Введите целое число: ");
            }

            return number;
        }

        public static void ShowTime(string message, Time time)
        {
            Console.WriteLine(message + time);
        }
    }
}
