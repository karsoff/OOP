using System;

namespace PracticalWork9
{
    public class TimeArray
    {
        private Time[] array;
        private static Random random = new Random();

        public int Length
        {
            get { return array.Length; }
        }

        // Конструктор без параметров.
        public TimeArray()
        {
            array = new Time[0];
        }

        // Конструктор со случайным заполнением.
        public TimeArray(int size)
        {
            if (size < 0)
                throw new ArgumentException("Размер массива не может быть отрицательным.");

            array = new Time[size];

            for (int i = 0; i < size; i++)
            {
                int hours = random.Next(0, 24);
                int minutes = random.Next(0, 60);
                array[i] = new Time(hours, minutes);
            }
        }

        // Конструктор для заполнения с клавиатуры.
        public TimeArray(int size, bool inputFromKeyboard)
        {
            if (size < 0)
                throw new ArgumentException("Размер массива не может быть отрицательным.");

            array = new Time[size];

            for (int i = 0; i < size; i++)
            {
                if (inputFromKeyboard)
                {
                    Console.WriteLine($"Элемент {i + 1}:");
                    int hours = UserInterface.ReadNonNegativeInt("Введите часы: ");
                    int minutes = UserInterface.ReadInt("Введите минуты: ");

                    while (minutes < 0 || minutes > 59)
                    {
                        Console.WriteLine("Минуты должны быть от 0 до 59.");
                        minutes = UserInterface.ReadInt("Введите минуты: ");
                    }

                    array[i] = new Time(hours, minutes);
                }
                else
                {
                    array[i] = new Time(0, 0);
                }
            }
        }

        // Индексатор с проверкой границ массива.
        public Time this[int index]
        {
            get
            {
                if (index < 0 || index >= array.Length)
                    throw new ArgumentException("Индекс выходит за границы массива.");

                return array[index];
            }
            set
            {
                if (index < 0 || index >= array.Length)
                    throw new ArgumentException("Индекс выходит за границы массива.");

                array[index] = value;
            }
        }

        public void Show()
        {
            if (array.Length == 0)
            {
                Console.WriteLine("Массив пустой.");
                return;
            }

            for (int i = 0; i < array.Length; i++)
                Console.WriteLine($"{i + 1}. {array[i]}");
        }
    }
}
