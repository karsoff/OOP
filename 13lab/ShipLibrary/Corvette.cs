using System;

namespace ShipLibrary
{
    public class Corvette : Ship
    {
        public override string TypeName { get { return "Корвет"; } }

        private int weaponCount;
        private int maxSpeed;

        public int WeaponCount
        {
            get { return weaponCount; }
            set { weaponCount = value >= 0 ? value : 0; }
        }

        public int MaxSpeed
        {
            get { return maxSpeed; }
            set { maxSpeed = value > 0 ? value : 1; }
        }

        public Corvette() : base()
        {
            WeaponCount = 5;
            MaxSpeed = 30;
        }

        public Corvette(string name, string port, double displacement,
            int yearBuilt, int weaponCount, int maxSpeed)
            : base(name, port, displacement, yearBuilt)
        {
            WeaponCount = weaponCount;
            MaxSpeed = maxSpeed;
        }

        public Corvette(Corvette other) : base(other)
        {
            WeaponCount = other.WeaponCount;
            MaxSpeed = other.MaxSpeed;
        }

        public override void Init()
        {
            base.Init();
            WeaponCount = ReadInt("Количество видов вооружения: ");
            MaxSpeed = ReadInt("Максимальная скорость: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            WeaponCount = random.Next(2, 11);
            MaxSpeed = random.Next(20, 51);
        }

        public new void ShowSimple()
        {
            Console.WriteLine("Корвет: {0}, скорость: {1} узлов", Name, MaxSpeed);
        }

        public override void Show()
        {
            Console.WriteLine("Корвет: {0}, порт: {1}, водоизмещение: {2} т, год: {3}, вооружение: {4}, скорость: {5} узлов",
                Name, Port, Displacement, YearBuilt, WeaponCount, MaxSpeed);
        }

        public override bool Equals(object obj)
        {
            Corvette other = obj as Corvette;

            return other != null && base.Equals(other) &&
                   WeaponCount == other.WeaponCount &&
                   MaxSpeed == other.MaxSpeed;
        }

        public override string ToString()
        {
            return "Корвет: " + Name + ", порт: " + Port +
                   ", водоизмещение: " + Displacement + " т, год: " + YearBuilt +
                   ", вооружение: " + WeaponCount + ", скорость: " + MaxSpeed + " узлов";
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), WeaponCount, MaxSpeed);
        }

        public override object Clone()
        {
            Corvette copy = (Corvette)MemberwiseClone();
            copy.Route = (string[])Route.Clone();
            return copy;
        }
    }
}
