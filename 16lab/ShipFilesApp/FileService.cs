using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;
using ShipLibrary;

namespace ShipFilesApp
{
    public static class FileService
    {
        public static void SaveBinary(string path, IEnumerable<Ship> ships)
        {
            List<ShipData> data = ships.Select(ShipData.FromShip).ToList();

            // Собственный двоичный формат на BinaryWriter.
            // BinaryFormatter в современных версиях .NET отключён по соображениям безопасности.
            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(stream, Encoding.UTF8))
            {
                writer.Write("SHIPSTACK16");
                writer.Write(data.Count);

                foreach (ShipData item in data)
                {
                    writer.Write(item.Type ?? "");
                    writer.Write(item.Name ?? "");
                    writer.Write(item.Port ?? "");
                    writer.Write(item.Displacement);
                    writer.Write(item.YearBuilt);
                    writer.Write(item.PassengerCapacity);
                    writer.Write(item.EnginePower);
                    writer.Write(item.MastCount);
                    writer.Write(item.SailArea);
                    writer.Write(item.WeaponCount);
                    writer.Write(item.MaxSpeed);

                    int routeCount = item.Route == null ? 0 : item.Route.Count;
                    writer.Write(routeCount);
                    for (int i = 0; i < routeCount; i++)
                        writer.Write(item.Route[i] ?? "");
                }

                writer.Flush();
            }
        }

        public static List<Ship> LoadBinary(string path)
        {
            List<Ship> ships = new List<Ship>();

            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.UTF8))
            {
                if (reader.ReadString() != "SHIPSTACK16")
                    throw new InvalidDataException("Файл не является файлом коллекции кораблей.");

                int count = reader.ReadInt32();
                if (count < 0 || count > 100000)
                    throw new InvalidDataException("Некорректное количество объектов в файле.");

                for (int i = 0; i < count; i++)
                {
                    ShipData item = new ShipData
                    {
                        Type = reader.ReadString(),
                        Name = reader.ReadString(),
                        Port = reader.ReadString(),
                        Displacement = reader.ReadDouble(),
                        YearBuilt = reader.ReadInt32(),
                        PassengerCapacity = reader.ReadInt32(),
                        EnginePower = reader.ReadInt32(),
                        MastCount = reader.ReadInt32(),
                        SailArea = reader.ReadDouble(),
                        WeaponCount = reader.ReadInt32(),
                        MaxSpeed = reader.ReadInt32()
                    };

                    int routeCount = reader.ReadInt32();
                    if (routeCount < 0 || routeCount > 10000)
                        throw new InvalidDataException("Некорректный маршрут корабля.");

                    for (int j = 0; j < routeCount; j++)
                        item.Route.Add(reader.ReadString());

                    ships.Add(item.ToShip());
                }
            }

            return ships;
        }

        public static void SaveJson(string path, IEnumerable<Ship> ships)
        {
            ShipFileData data = new ShipFileData
            {
                Ships = ships.Select(ShipData.FromShip).ToList()
            };

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data, options), Encoding.UTF8);
        }

        public static List<Ship> LoadJson(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            ShipFileData data = JsonSerializer.Deserialize<ShipFileData>(json);

            if (data == null || data.Ships == null)
                throw new InvalidDataException("В JSON-файле нет списка кораблей.");

            return data.Ships.Select(item => item.ToShip()).ToList();
        }

        public static void SaveXml(string path, IEnumerable<Ship> ships)
        {
            ShipFileData data = new ShipFileData
            {
                Ships = ships.Select(ShipData.FromShip).ToList()
            };

            XmlSerializer serializer = new XmlSerializer(typeof(ShipFileData));
            using (FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write))
                serializer.Serialize(stream, data);
        }

        public static List<Ship> LoadXml(string path)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(ShipFileData));
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                ShipFileData data = serializer.Deserialize(stream) as ShipFileData;

                if (data == null || data.Ships == null)
                    throw new InvalidDataException("В XML-файле нет списка кораблей.");

                return data.Ships.Select(item => item.ToShip()).ToList();
            }
        }

        public static List<Ship> Load(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();

            switch (extension)
            {
                case ".bin": return LoadBinary(path);
                case ".json": return LoadJson(path);
                case ".xml": return LoadXml(path);
                default: throw new InvalidDataException("Неизвестный формат файла.");
            }
        }
    }
}
