using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ShipLibrary;

namespace LinQApp
{
    class Program
    {
        // Коллекция 1: море (SortedDictionary).
        // Коллекция 2: порт (List).
        static SortedDictionary<string, List<Port>> seas =
            new SortedDictionary<string, List<Port>>();

        static List<Ship> allShips = new List<Ship>();

        static void Main()
        {
            Console.WriteLine("ЛАБОРАТОРНАЯ РАБОТА №14. ВАРИАНТ 14");
            FillCollections();

            Console.WriteLine("\nИСХОДНЫЕ ДАННЫЕ");
            ShowSeas();

            Console.WriteLine("\nЧАСТЬ 1. ЗАПРОСЫ LINQ TO OBJECTS");
            QueryWhere();
            QuerySetOperations();
            QueryAggregates();
            QueryGroupBy();
            QueryLet();
            QueryJoin();
            CompareForAndWhere();

            Console.WriteLine("\nЧАСТЬ 2. МЕТОДЫ РАСШИРЕНИЯ СОБСТВЕННОЙ КОЛЛЕКЦИИ");
            PartTwo();

            Console.WriteLine("\nРабота завершена. Нажмите любую клавишу.");
            Console.ReadKey();
        }

        static void FillCollections()
        {
            Port kaliningrad = new Port("Калининград");
            kaliningrad.Ships.Add(new Steamboat("Шторм", "Калининград", 24357, 1951, 1190, 6709));
            kaliningrad.Ships.Add(new Corvette("Север", "Калининград", 6500, 2002, 3, 44));
            kaliningrad.Ships.Add(new Sailboat("Заря", "Калининград", 1582, 2014, 1, 270));

            Port vladivostok = new Port("Владивосток");
            vladivostok.Ships.Add(new Sailboat("Волна", "Владивосток", 13302, 1958, 4, 268));
            vladivostok.Ships.Add(new Steamboat("Шторм", "Владивосток", 23402, 1978, 589, 20796));
            vladivostok.Ships.Add(new Corvette("Заря", "Владивосток", 8622, 2012, 9, 35));

            Port murmansk = new Port("Мурманск");
            murmansk.Ships.Add(new Corvette("Восток", "Мурманск", 16313, 1960, 3, 43));
            murmansk.Ships.Add(new Steamboat("Моряк", "Мурманск", 17146, 1994, 1309, 24161));
            murmansk.Ships.Add(new Sailboat("Бриз", "Мурманск", 9200, 1986, 2, 310));

            Port sochi = new Port("Сочи");
            sochi.Ships.Add(new Corvette("Волна", "Сочи", 21740, 1984, 8, 29));
            sochi.Ships.Add(new Sailboat("Восток", "Сочи", 23722, 1979, 4, 350));
            sochi.Ships.Add(new Steamboat("Маяк", "Сочи", 12000, 2001, 800, 15000));

            seas.Add("Балтийское море", new List<Port> { kaliningrad });
            seas.Add("Японское море", new List<Port> { vladivostok });
            seas.Add("Баренцево море", new List<Port> { murmansk });
            seas.Add("Черное море", new List<Port> { sochi });

            foreach (var sea in seas)
                foreach (Port port in sea.Value)
                    allShips.AddRange(port.Ships);
        }

        static void ShowSeas()
        {
            foreach (var sea in seas)
            {
                Console.WriteLine("\n" + sea.Key);
                foreach (Port port in sea.Value)
                {
                    Console.WriteLine("  Порт: " + port.Name);
                    foreach (Ship ship in port.Ships)
                        Console.WriteLine("    " + ship);
                }
            }
        }

        // a) Where: запрос и методы расширения.
        static void QueryWhere()
        {
            Console.WriteLine("\n1. ВЫБОРКА WHERE: корабли с водоизмещением больше 10000 т");

            var querySyntax =
                from ship in allShips
                where ship.Displacement > 10000
                select ship;

            Console.WriteLine("LINQ-запрос:");
            foreach (Ship ship in querySyntax) Console.WriteLine(ship);

            var methodSyntax = allShips
                .Where(ship => ship.Displacement > 10000)
                .Select(ship => ship);

            Console.WriteLine("Методы расширения:");
            foreach (Ship ship in methodSyntax) Console.WriteLine(ship);
        }

        // b) Union, Except, Intersect.
        static void QuerySetOperations()
        {
            Console.WriteLine("\n2. ОПЕРАЦИИ НАД МНОЖЕСТВАМИ");

            List<Ship> first = seas["Балтийское море"][0].Ships;
            List<Ship> second = seas["Японское море"][0].Ships;

            var firstQuery = from ship in first select ship;
            var secondQuery = from ship in second select ship;

            Console.WriteLine("Union (объединение), LINQ:");
            foreach (Ship ship in firstQuery.Union(secondQuery)) Console.WriteLine(ship.Name);

            Console.WriteLine("Except (разность), LINQ:");
            foreach (Ship ship in firstQuery.Except(secondQuery)) Console.WriteLine(ship.Name);

            Console.WriteLine("Intersect (пересечение), LINQ:");
            foreach (Ship ship in firstQuery.Intersect(secondQuery)) Console.WriteLine(ship.Name);

            Console.WriteLine("Те же операции методами расширения:");
            foreach (Ship ship in first.Union(second)) Console.WriteLine("Union: " + ship.Name);
            foreach (Ship ship in first.Except(second)) Console.WriteLine("Except: " + ship.Name);
            foreach (Ship ship in first.Intersect(second)) Console.WriteLine("Intersect: " + ship.Name);
        }

        // c) Sum, Max, Min, Average.
        static void QueryAggregates()
        {
            Console.WriteLine("\n3. АГРЕГИРОВАНИЕ ПО ВОДОИЗМЕЩЕНИЮ");

            var queryValues = from ship in allShips select ship.Displacement;
            Console.WriteLine("LINQ-запрос: сумма = " + queryValues.Sum());
            Console.WriteLine("LINQ-запрос: максимум = " + queryValues.Max());
            Console.WriteLine("LINQ-запрос: минимум = " + queryValues.Min());
            Console.WriteLine("LINQ-запрос: среднее = " + queryValues.Average());

            Console.WriteLine("Методы расширения:");
            Console.WriteLine("Сумма = " + allShips.Sum(ship => ship.Displacement));
            Console.WriteLine("Максимум = " + allShips.Max(ship => ship.Displacement));
            Console.WriteLine("Минимум = " + allShips.Min(ship => ship.Displacement));
            Console.WriteLine("Среднее = " + allShips.Average(ship => ship.Displacement));
        }

        // d) GroupBy.
        static void QueryGroupBy()
        {
            Console.WriteLine("\n4. ГРУППИРОВКА ПО ТИПУ КОРАБЛЯ");

            var querySyntax =
                from ship in allShips
                group ship by ship.TypeName into shipGroup
                select shipGroup;

            Console.WriteLine("LINQ-запрос:");
            foreach (var group in querySyntax)
            {
                Console.WriteLine(group.Key + ": " + group.Count());
                foreach (Ship ship in group) Console.WriteLine("  " + ship.Name);
            }

            Console.WriteLine("Метод расширения:");
            var methodSyntax = allShips.GroupBy(ship => ship.TypeName);
            foreach (var group in methodSyntax)
                Console.WriteLine(group.Key + ": " + group.Count());
        }

        // e) Let.
        static void QueryLet()
        {
            Console.WriteLine("\n5. LET: получение нового типа с расчётным полем");

            var querySyntax =
                from ship in allShips
                let age = 2026 - ship.YearBuilt
                where age >= 20
                select new { ship.Name, ship.TypeName, Age = age };

            Console.WriteLine("LINQ-запрос:");
            foreach (var item in querySyntax)
                Console.WriteLine(item.Name + ", " + item.TypeName + ", возраст: " + item.Age);

            Console.WriteLine("Методы расширения:");
            var methodSyntax = allShips
                .Select(ship => new { ship.Name, ship.TypeName, Age = 2026 - ship.YearBuilt })
                .Where(item => item.Age >= 20);

            foreach (var item in methodSyntax)
                Console.WriteLine(item.Name + ", " + item.TypeName + ", возраст: " + item.Age);
        }

        // f) Join.
        static void QueryJoin()
        {
            Console.WriteLine("\n6. JOIN: соединение портов и кораблей по названию порта");

            List<Port> ports = seas.Values.SelectMany(list => list).ToList();

            var querySyntax =
                from port in ports
                join ship in allShips on port.Name equals ship.Port
                select new { PortName = port.Name, ShipName = ship.Name, ShipType = ship.TypeName };

            Console.WriteLine("LINQ-запрос:");
            foreach (var item in querySyntax)
                Console.WriteLine(item.PortName + " — " + item.ShipType + " " + item.ShipName);

            Console.WriteLine("Метод расширения:");
            var methodSyntax = ports.Join(allShips,
                port => port.Name,
                ship => ship.Port,
                (port, ship) => new { PortName = port.Name, ShipName = ship.Name, ShipType = ship.TypeName });

            foreach (var item in methodSyntax)
                Console.WriteLine(item.PortName + " — " + item.ShipType + " " + item.ShipName);
        }

        // Сравнение Where с обычным циклом for.
        static void CompareForAndWhere()
        {
            Console.WriteLine("\n7. СРАВНЕНИЕ WHERE И ЦИКЛА FOR");

            int repetitions = 20000;
            int countFor = 0;
            Stopwatch swFor = Stopwatch.StartNew();

            for (int r = 0; r < repetitions; r++)
                for (int i = 0; i < allShips.Count; i++)
                    if (allShips[i].Displacement > 10000) countFor++;

            swFor.Stop();

            int countWhere = 0;
            Stopwatch swWhere = Stopwatch.StartNew();

            for (int r = 0; r < repetitions; r++)
                countWhere += allShips.Where(ship => ship.Displacement > 10000).Count();

            swWhere.Stop();

            Console.WriteLine("Количество найденных элементов (for): " + countFor);
            Console.WriteLine("Время for: " + swFor.Elapsed.TotalMilliseconds + " мс");
            Console.WriteLine("Количество найденных элементов (Where): " + countWhere);
            Console.WriteLine("Время Where: " + swWhere.Elapsed.TotalMilliseconds + " мс");
            Console.WriteLine("Вывод: время зависит от объёма данных, числа повторений и оптимизации среды выполнения.");
        }

        static void PartTwo()
        {
            MyNewCollection<Ship> collection = new MyNewCollection<Ship>();
            foreach (Ship ship in allShips) collection.Add(ship);

            Console.WriteLine("\n1. Выборка: корабли с водоизмещением больше 10000 т");
            var selected = collection.Filter(ship => ship.Displacement > 10000);
            foreach (Ship ship in selected) Console.WriteLine(ship);

            Console.WriteLine("\n2. Агрегирование: сумма водоизмещений");
            double sum = collection.AggregateValue(
                ship => ship.Displacement,
                values => values.Sum());
            Console.WriteLine("Сумма = " + sum);

            Console.WriteLine("\n3. Сортировка по водоизмещению по убыванию");
            var sorted = collection.SortBy(ship => ship.Displacement, false);
            foreach (Ship ship in sorted) Console.WriteLine(ship);

            Console.WriteLine("\n4. Группировка по типу корабля");
            var groups = collection.GroupByKey(ship => ship.TypeName);
            foreach (var group in groups)
                Console.WriteLine(group.Key + ": " + group.Count());
        }
    }
}
