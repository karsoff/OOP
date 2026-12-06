using System;

namespace PracticalWork9
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("\nЧАСТЬ 1. КЛАСС TIME");

                int hours = UserInterface.ReadNonNegativeInt("Введите часы: ");
                int minutes = UserInterface.ReadInt("Введите минуты: ");

                while (minutes < 0 || minutes > 59)
                {
                    Console.WriteLine("Минуты должны быть от 0 до 59.");
                    minutes = UserInterface.ReadInt("Введите минуты: ");
                }

                Time firstTime = new Time(hours, minutes);
                UserInterface.ShowTime("Исходное время: ", firstTime);

                int subtract = UserInterface.ReadNonNegativeInt(
                    "Сколько минут вычесть: ");

                Time resultMethod = firstTime.SubtractMinutes(subtract);
                UserInterface.ShowTime("Результат метода класса: ", resultMethod);

                Time resultStatic = Time.SubtractMinutes(firstTime, subtract);
                UserInterface.ShowTime("Результат статической функции: ", resultStatic);

                Console.WriteLine("\nЧАСТЬ 2. ПЕРЕГРУЗКА ОПЕРАЦИЙ");

                Time time1 = new Time(2, 30);
                Time time2 = new Time(1, 45);

                UserInterface.ShowTime("Первое время: ", time1);
                UserInterface.ShowTime("Второе время: ", time2);

                Time minus = --time1;
                UserInterface.ShowTime("После --: ", minus);

                int fullHours = (int)time1;
                Console.WriteLine("(int)Time: " + fullHours);

                bool check = time1;
                Console.WriteLine("(bool)Time: " + check);

                Time addMinutes1 = time1 + 20;
                UserInterface.ShowTime("Time + 20: ", addMinutes1);

                Time addMinutes2 = 15 + time1;
                UserInterface.ShowTime("15 + Time: ", addMinutes2);

                Time sum = time1 + time2;
                UserInterface.ShowTime("Time + Time: ", sum);

                Console.WriteLine("\nЧАСТЬ 3. КЛАСС-КОЛЛЕКЦИЯ TIMEARRAY");

                int count = UserInterface.ReadNonNegativeInt(
                    "Введите количество элементов массива: ");

                Console.WriteLine("\nСоздание массива вручную:");
                TimeArray manualArray = new TimeArray(count, true);
                manualArray.Show();

                Console.WriteLine("\nСоздание случайного массива:");
                TimeArray randomArray = new TimeArray(count);
                randomArray.Show();

                int maxIndex = FindMax(randomArray);

                if (maxIndex == -1)
                    Console.WriteLine("Массив пустой.");
                else
                {
                    Console.WriteLine("Номер максимального элемента: " + (maxIndex + 1));
                    Console.WriteLine("Максимальное время: " + randomArray[maxIndex]);
                }

                Console.WriteLine("\nКоличество созданных объектов Time: " +
                                  Time.ObjectCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        // Возвращает индекс элемента с максимальным временем.
        static int FindMax(TimeArray timeArray)
        {
            if (timeArray.Length == 0)
                return -1;

            int maxIndex = 0;

            for (int i = 1; i < timeArray.Length; i++)
            {
                int currentMinutes = timeArray[i].Hours * 60
                                   + timeArray[i].Minutes;

                int maxMinutes = timeArray[maxIndex].Hours * 60
                               + timeArray[maxIndex].Minutes;

                if (currentMinutes > maxMinutes)
                    maxIndex = i;
            }

            return maxIndex;
        }
    }
}
