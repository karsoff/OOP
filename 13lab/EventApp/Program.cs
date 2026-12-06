using System;
using ShipLibrary;

namespace EventApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №13. ПРОГРАММА, УПРАВЛЯЕМАЯ СОБЫТИЯМИ");

            MyNewCollection<Ship> first = new MyNewCollection<Ship>("Первая коллекция");
            MyNewCollection<Ship> second = new MyNewCollection<Ship>("Вторая коллекция");

            Journal journal1 = new Journal();
            Journal journal2 = new Journal();

            // Первый журнал подписан на оба события первой коллекции.
            first.CollectionCountChanged += journal1.CollectionCountChanged;
            first.CollectionReferenceChanged += journal1.CollectionReferenceChanged;

            // Второй журнал подписан на замену элементов в обеих коллекциях.
            first.CollectionReferenceChanged += journal2.CollectionReferenceChanged;
            second.CollectionReferenceChanged += journal2.CollectionReferenceChanged;

            Console.WriteLine("\n1. Добавление элементов в коллекции");
            first.AddDefaults();
            first.AddDefaults();
            second.AddDefaults();
            second.AddDefaults();

            Ship[] extraFirst =
            {
                new Steamboat("Волна", "Сочи", 12000, 1998, 500, 8000),
                new Sailboat("Бриз", "Калининград", 2500, 2005, 3, 400)
            };

            Ship[] extraSecond =
            {
                new Corvette("Страж", "Североморск", 1800, 2015, 6, 35)
            };

            first.Add(extraFirst);
            second.Add(extraSecond);

            Console.WriteLine("\nПервая коллекция:");
            ShowCollection(first);

            Console.WriteLine("\nВторая коллекция:");
            ShowCollection(second);

            Console.WriteLine("\n2. Сортировка первой коллекции по водоизмещению");
            first.Sort();
            ShowCollection(first);

            Console.WriteLine("\n3. Удаление элементов");
            first.Remove(0);
            second.Remove(1);

            Console.WriteLine("\n4. Замена элементов через индексатор");
            first[0] = new Corvette("Молния", "Мурманск", 3200, 2020, 8, 42);
            second[0] = new Sailboat("Парус", "Сочи", 1500, 2018, 2, 220);

            Console.WriteLine("\nПервая коллекция после изменений:");
            ShowCollection(first);

            Console.WriteLine("\nВторая коллекция после изменений:");
            ShowCollection(second);

            Console.WriteLine("\n5. Журнал №1");
            journal1.Show();

            Console.WriteLine("\n6. Журнал №2");
            journal2.Show();

            Console.WriteLine("\nНажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void ShowCollection(MyNewCollection<Ship> collection)
        {
            Console.WriteLine(collection.Name + ". Количество элементов: " + collection.Length);

            int number = 1;
            foreach (Ship ship in collection)
            {
                Console.Write(number + ". ");
                ship.Show();
                number++;
            }
        }
    }
}
