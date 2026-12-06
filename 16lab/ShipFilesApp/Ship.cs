using System;

namespace ShipLibrary
{
    public abstract class Ship : IInit, IComparable, ICloneable
    {
        protected static Random random = new Random();

        private string name;
        private string port;
        private double displacement;
        private int yearBuilt;
        private string[] route;

        public abstract string TypeName { get; }

        public string Name
        {
            get { return name; }
            set { name = string.IsNullOrWhiteSpace(value) ? "Без названия" : value; }
        }

        public string Port
        {
            get { return port; }
            set { port = string.IsNullOrWhiteSpace(value) ? "Не указан" : value; }
        }

        public double Displacement
        {
            get { return displacement; }
            set { displacement = value > 0 ? value : 1; }
        }

        public int YearBuilt
        {
            get { return yearBuilt; }
            set { yearBuilt = value >= 1800 && value <= 2100 ? value : 2000; }
        }

        // Массив нужен, чтобы показать разницу глубокого и поверхностного копирования.
        public string[] Route
        {
            get { return route; }
            set { route = value ?? new string[0]; }
        }

        public Ship()
        {
            Name = "Корабль";
            Port = "Не указан";
            Displacement = 1;
            YearBuilt = 2000;
            Route = new string[] { "Порт отправления", "Порт назначения" };
        }

        public Ship(string name, string port, double displacement, int yearBuilt)
        {
            Name = name;
            Port = port;
            Displacement = displacement;
            YearBuilt = yearBuilt;
            Route = new string[] { "Порт отправления", "Порт назначения" };
        }

        // Конструктор копирования.
        public Ship(Ship other)
        {
            if (other == null)
                throw new ArgumentException("Нельзя копировать пустой объект.");

            Name = other.Name;
            Port = other.Port;
            Displacement = other.Displacement;
            YearBuilt = other.YearBuilt;
            Route = (string[])other.Route.Clone();
        }

        public virtual void Init()
        {
            Console.Write("Название корабля: ");
            Name = Console.ReadLine();

            Console.Write("Порт приписки: ");
            Port = Console.ReadLine();

            Displacement = ReadDouble("Водоизмещение: ");
            YearBuilt = ReadInt("Год постройки: ");
        }

        public virtual void RandomInit()
        {
            string[] names = { "Волна", "Моряк", "Север", "Восток", "Заря", "Шторм" };
            string[] ports = { "Сочи", "Мурманск", "Владивосток", "Калининград" };

            Name = names[random.Next(names.Length)] + random.Next(1, 100);
            Port = ports[random.Next(ports.Length)];
            Displacement = random.Next(500, 30001);
            YearBuilt = random.Next(1950, 2027);
            Route = new string[]
            {
                ports[random.Next(ports.Length)],
                ports[random.Next(ports.Length)]
            };
        }

        // Невиртуальный метод: при вызове через Ship выполняется именно эта версия.
        public void ShowSimple()
        {
            Console.WriteLine("Корабль: {0}, порт: {1}, водоизмещение: {2} т, год: {3}",
                Name, Port, Displacement, YearBuilt);
        }

        // Виртуальный метод: выбирается версия по фактическому типу объекта.
        public virtual void Show()
        {
            Console.WriteLine("Корабль: {0}, порт: {1}, водоизмещение: {2} т, год: {3}",
                Name, Port, Displacement, YearBuilt);
        }

        public override string ToString()
        {
            return TypeName + ": " + Name + ", порт: " + Port +
                   ", водоизмещение: " + Displacement + " т, год: " + YearBuilt;
        }

        public override bool Equals(object obj)
        {
            Ship other = obj as Ship;

            if (other == null)
                return false;

            return GetType() == other.GetType() &&
                   Name == other.Name &&
                   Port == other.Port &&
                   Displacement == other.Displacement &&
                   YearBuilt == other.YearBuilt;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, Port, Displacement, YearBuilt);
        }

        // Сортировка по умолчанию — по названию.
        public int CompareTo(object obj)
        {
            Ship other = obj as Ship;

            if (other == null)
                throw new ArgumentException("Объект не является кораблём.");

            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }

        // Глубокое копирование: отдельно копируется массив маршрута.
        public virtual object Clone()
        {
            Ship copy = (Ship)MemberwiseClone();
            copy.Route = (string[])Route.Clone();
            return copy;
        }

        // Поверхностное копирование: массив Route остаётся общим.
        public Ship ShallowCopy()
        {
            return (Ship)MemberwiseClone();
        }

        protected static int ReadInt(string message)
        {
            int value;
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Ошибка. Введите целое число: ");

            return value;
        }

        protected static double ReadDouble(string message)
        {
            double value;
            Console.Write(message);

            while (!double.TryParse(Console.ReadLine(), out value) ||
                   double.IsNaN(value) || double.IsInfinity(value))
                Console.Write("Ошибка. Введите число: ");

            return value;
        }
    }
}
