using System;

namespace ShipLibrary
{
    public class Sailboat : Ship
    {
        public override string TypeName { get { return "Парусник"; } }

        private int mastCount;
        private double sailArea;

        public int MastCount
        {
            get { return mastCount; }
            set { mastCount = value > 0 ? value : 1; }
        }

        public double SailArea
        {
            get { return sailArea; }
            set { sailArea = value > 0 ? value : 1; }
        }

        public Sailboat() : base()
        {
            MastCount = 2;
            SailArea = 100;
        }

        public Sailboat(string name, string port, double displacement,
            int yearBuilt, int mastCount, double sailArea)
            : base(name, port, displacement, yearBuilt)
        {
            MastCount = mastCount;
            SailArea = sailArea;
        }

        public Sailboat(Sailboat other) : base(other)
        {
            MastCount = other.MastCount;
            SailArea = other.SailArea;
        }

        public override void Init()
        {
            base.Init();
            MastCount = ReadInt("Количество мачт: ");
            SailArea = ReadDouble("Площадь парусов: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            MastCount = random.Next(1, 5);
            SailArea = random.Next(50, 1501);
        }

        public new void ShowSimple()
        {
            Console.WriteLine("Парусник: {0}, мачт: {1}", Name, MastCount);
        }

        public override void Show()
        {
            Console.WriteLine("Парусник: {0}, порт: {1}, водоизмещение: {2} т, год: {3}, мачт: {4}, площадь парусов: {5} м2",
                Name, Port, Displacement, YearBuilt, MastCount, SailArea);
        }

        public override bool Equals(object obj)
        {
            Sailboat other = obj as Sailboat;

            return other != null && base.Equals(other) &&
                   MastCount == other.MastCount &&
                   SailArea == other.SailArea;
        }

        public override string ToString()
        {
            return "Парусник: " + Name + ", порт: " + Port +
                   ", водоизмещение: " + Displacement + " т, год: " + YearBuilt +
                   ", мачт: " + MastCount + ", площадь парусов: " + SailArea + " м2";
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), MastCount, SailArea);
        }

        public override object Clone()
        {
            Sailboat copy = (Sailboat)MemberwiseClone();
            copy.Route = (string[])Route.Clone();
            return copy;
        }
    }
}
