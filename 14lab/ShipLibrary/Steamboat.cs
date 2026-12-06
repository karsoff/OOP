using System;

namespace ShipLibrary
{
    public class Steamboat : Ship
    {
        public override string TypeName { get { return "Пароход"; } }

        private int passengerCapacity;
        private int enginePower;

        public int PassengerCapacity
        {
            get { return passengerCapacity; }
            set { passengerCapacity = value >= 0 ? value : 0; }
        }

        public int EnginePower
        {
            get { return enginePower; }
            set { enginePower = value > 0 ? value : 1; }
        }

        public Steamboat() : base()
        {
            PassengerCapacity = 100;
            EnginePower = 5000;
        }

        public Steamboat(string name, string port, double displacement,
            int yearBuilt, int passengerCapacity, int enginePower)
            : base(name, port, displacement, yearBuilt)
        {
            PassengerCapacity = passengerCapacity;
            EnginePower = enginePower;
        }

        public Steamboat(Steamboat other) : base(other)
        {
            PassengerCapacity = other.PassengerCapacity;
            EnginePower = other.EnginePower;
        }

        public override void Init()
        {
            base.Init();
            PassengerCapacity = ReadInt("Количество пассажиров: ");
            EnginePower = ReadInt("Мощность двигателя: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            PassengerCapacity = random.Next(50, 1501);
            EnginePower = random.Next(1000, 30001);
        }

        public new void ShowSimple()
        {
            Console.WriteLine("Пароход: {0}, порт: {1}, пассажиров: {2}",
                Name, Port, PassengerCapacity);
        }

        public override void Show()
        {
            Console.WriteLine("Пароход: {0}, порт: {1}, водоизмещение: {2} т, год: {3}, пассажиров: {4}, мощность: {5} л.с.",
                Name, Port, Displacement, YearBuilt, PassengerCapacity, EnginePower);
        }

        public override bool Equals(object obj)
        {
            Steamboat other = obj as Steamboat;

            return other != null && base.Equals(other) &&
                   PassengerCapacity == other.PassengerCapacity &&
                   EnginePower == other.EnginePower;
        }

        public override string ToString()
        {
            return "Пароход: " + Name + ", порт: " + Port +
                   ", водоизмещение: " + Displacement + " т, год: " + YearBuilt +
                   ", пассажиров: " + PassengerCapacity + ", мощность: " + EnginePower + " л.с.";
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), PassengerCapacity, EnginePower);
        }

        public override object Clone()
        {
            Steamboat copy = (Steamboat)MemberwiseClone();
            copy.Route = (string[])Route.Clone();
            return copy;
        }
    }
}
