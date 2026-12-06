using System;
using System.Collections;
using ShipLibrary;

namespace ShipApp
{
    class Program
    {
        static void Main()
        {
            Ship[] ships = CreateShips();


            PartOne(ships);
            PartTwo(ships);
            PartThree(ships);

            Console.WriteLine("\nРабота завершена. Нажмите любую клавишу.");
            Console.ReadKey();
        }

        static Ship[] CreateShips()
        {
            Ship[] ships = new Ship[12];

            for (int i = 0; i < ships.Length; i++)
            {
                switch (i % 4)
                {
                    case 0:
                        ships[i] = new Steamboat();
                        break;
                    case 1:
                        ships[i] = new Sailboat();
                        break;
                    default:
                        ships[i] = new Corvette();
                        break;
                }

                ships[i].RandomInit();
            }

            return ships;
        }

        static void PartOne(Ship[] ships)
        {
            Console.WriteLine("\nЧАСТЬ 1. НАСЛЕДОВАНИЕ И ВИРТУАЛЬНЫЕ ФУНКЦИИ");

            Console.WriteLine("\nПросмотр невиртуальным методом ShowSimple():");
            foreach (Ship ship in ships)
                ship.ShowSimple();

            Console.WriteLine("\nПросмотр виртуальным методом Show():");
            foreach (Ship ship in ships)
                ship.Show();

            Console.WriteLine("\nПроверка Equals:");
            Console.WriteLine("Первый объект равен самому себе: " +
                              ships[0].Equals(ships[0]));
            Console.WriteLine("Первый объект равен второму: " +
                              ships[0].Equals(ships[1]));
        }

        static void PartTwo(Ship[] ships)
        {
            Console.WriteLine("\nЧАСТЬ 2. ДИНАМИЧЕСКАЯ ИДЕНТИФИКАЦИЯ ТИПОВ");

            Console.WriteLine("\n1. Парусники и их водоизмещение (is):");
            foreach (Ship ship in ships)
            {
                if (ship is Sailboat)
                {
                    Sailboat sailboat = (Sailboat)ship;
                    Console.WriteLine(sailboat.Name + " — " +
                                      sailboat.Displacement + " т");
                }
            }

            Console.Write("\nВведите порт для поиска пароходов: ");
            string port = Console.ReadLine();

            Console.WriteLine("2. Пароходы, приписанные к порту " + port + " (as):");
            foreach (Ship ship in ships)
            {
                Steamboat steamboat = ship as Steamboat;

                if (steamboat != null &&
                    string.Equals(steamboat.Port, port,
                        StringComparison.OrdinalIgnoreCase))
                {
                    steamboat.Show();
                }
            }

            Console.WriteLine("\n3. Количество корветов (typeof и GetType):");
            int count = 0;

            foreach (Ship ship in ships)
            {
                if (ship.GetType() == typeof(Corvette))
                    count++;
            }

            Console.WriteLine("Количество корветов: " + count);
        }

        static void PartThree(Ship[] ships)
        {
            Console.WriteLine("\nЧАСТЬ 3. ИНТЕРФЕЙСЫ, СОРТИРОВКА И КЛОНИРОВАНИЕ");

            Console.WriteLine("\n1. Сортировка по названию через IComparable:");
            Array.Sort(ships);
            foreach (Ship ship in ships)
                ship.Show();

            Console.WriteLine("\n2. Сортировка по водоизмещению через IComparer:");
            Array.Sort(ships, new SortByDisplacement());
            foreach (Ship ship in ships)
                Console.WriteLine(ship.Name + " — " + ship.Displacement + " т");

            Console.Write("\nВведите водоизмещение для бинарного поиска: ");
            double displacement;
            while (!double.TryParse(Console.ReadLine(), out displacement) ||
                   displacement <= 0)
            {
                Console.Write("Введите положительное число: ");
            }

            Ship key = new Steamboat("Поиск", "Поиск", displacement, 2000, 0, 1);
            int index = Array.BinarySearch(ships, key,
                new SortByDisplacement());

            if (index >= 0)
            {
                Console.WriteLine("Элемент найден:");
                ships[index].Show();
            }
            else
            {
                Console.WriteLine("Элемент с таким водоизмещением не найден.");
            }

            Console.WriteLine("\n3. Интерфейс IInit и класс, не входящий в иерархию:");
            IInit[] objects = new IInit[]
            {
                new Steamboat(),
                new Sailboat(),
                new Corvette(),
                new Buoy()
            };

            Console.WriteLine("Случайное заполнение объектов через RandomInit():");
            foreach (IInit item in objects)
            {
                item.RandomInit();
                ShowInitObject(item);
            }

            Console.WriteLine("\nВызов Init() для объекта Buoy:");
            objects[4].Init();
            ShowInitObject(objects[4]);

            Console.WriteLine("\n4. Клонирование и поверхностное копирование:");
            Ship original = ships[0];
            Ship deepCopy = (Ship)original.Clone();
            Ship shallowCopy = original.ShallowCopy();

            Console.WriteLine("Исходный маршрут: " + string.Join(" -> ", original.Route));
            Console.WriteLine("Глубокая копия: " + string.Join(" -> ", deepCopy.Route));
            Console.WriteLine("Поверхностная копия: " + string.Join(" -> ", shallowCopy.Route));

            shallowCopy.Route[0] = "Изменённый порт";

            Console.WriteLine("\nПосле изменения маршрута поверхностной копии:");
            Console.WriteLine("Исходный объект: " + string.Join(" -> ", original.Route));
            Console.WriteLine("Глубокая копия: " + string.Join(" -> ", deepCopy.Route));
            Console.WriteLine("Поверхностная копия: " + string.Join(" -> ", shallowCopy.Route));
        }

        static void ShowInitObject(IInit item)
        {
            if (item is Ship ship)
                ship.Show();
            else if (item is Buoy buoy)
                buoy.Show();
        }
    }

    // Класс не относится к иерархии Ship, но реализует IInit.
    public class Buoy : IInit
    {
        public string Name { get; set; }
        public int Number { get; set; }

        static Random random = new Random();

        public Buoy()
        {
            Name = "Буй";
            Number = 1;
        }

        public void Init()
        {
            Console.Write("Название буя: ");
            Name = Console.ReadLine();

            Console.Write("Номер буя: ");
            int number;
            while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
                Console.Write("Введите положительный номер: ");

            Number = number;
        }

        public void RandomInit()
        {
            string[] names = { "Морской", "Навигационный", "Сигнальный", "Портовый" };
            Name = names[random.Next(names.Length)];
            Number = random.Next(1, 100);
        }

        public void Show()
        {
            Console.WriteLine("Буй: " + Name + ", номер: " + Number);
        }
    }
}
