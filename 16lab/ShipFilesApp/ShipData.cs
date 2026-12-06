using System;
using System.Collections.Generic;
using ShipLibrary;

namespace ShipFilesApp
{
    // DTO-класс нужен для сохранения разных наследников Ship в JSON и XML.
    public class ShipData
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Port { get; set; }
        public double Displacement { get; set; }
        public int YearBuilt { get; set; }
        public int PassengerCapacity { get; set; }
        public int EnginePower { get; set; }
        public int MastCount { get; set; }
        public double SailArea { get; set; }
        public int WeaponCount { get; set; }
        public int MaxSpeed { get; set; }
        public List<string> Route { get; set; }

        public ShipData()
        {
            Route = new List<string>();
        }

        public static ShipData FromShip(Ship ship)
        {
            ShipData data = new ShipData
            {
                Type = ship.TypeName,
                Name = ship.Name,
                Port = ship.Port,
                Displacement = ship.Displacement,
                YearBuilt = ship.YearBuilt,
                Route = new List<string>(ship.Route ?? Array.Empty<string>())
            };

            if (ship is Steamboat steamboat)
            {
                data.PassengerCapacity = steamboat.PassengerCapacity;
                data.EnginePower = steamboat.EnginePower;
            }
            else if (ship is Sailboat sailboat)
            {
                data.MastCount = sailboat.MastCount;
                data.SailArea = sailboat.SailArea;
            }
            else if (ship is Corvette corvette)
            {
                data.WeaponCount = corvette.WeaponCount;
                data.MaxSpeed = corvette.MaxSpeed;
            }

            return data;
        }

        public Ship ToShip()
        {
            Ship ship;

            switch (Type)
            {
                case "Пароход":
                    ship = new Steamboat(Name, Port, Displacement, YearBuilt,
                        PassengerCapacity, EnginePower);
                    break;
                case "Парусник":
                    ship = new Sailboat(Name, Port, Displacement, YearBuilt,
                        MastCount, SailArea);
                    break;
                case "Корвет":
                    ship = new Corvette(Name, Port, Displacement, YearBuilt,
                        WeaponCount, MaxSpeed);
                    break;
                default:
                    throw new InvalidOperationException("Неизвестный тип корабля: " + Type);
            }

            ship.Route = Route == null ? Array.Empty<string>() : Route.ToArray();
            return ship;
        }
    }

    public class ShipFileData
    {
        public List<ShipData> Ships { get; set; } = new List<ShipData>();
    }
}
