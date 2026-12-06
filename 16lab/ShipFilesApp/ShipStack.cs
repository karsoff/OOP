using System;
using System.Collections;
using System.Collections.Generic;
using ShipLibrary;

namespace ShipFilesApp
{
    // Собственная коллекция "Стек" из лабораторной работы №12.
    public class ShipStack : ICollection<Ship>, IEnumerable<Ship>
    {
        private readonly List<Ship> items = new List<Ship>();

        public int Count { get { return items.Count; } }
        public bool IsReadOnly { get { return false; } }

        // Новый элемент помещается на вершину стека.
        public void Add(Ship item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            items.Insert(0, item);
        }

        public Ship Pop()
        {
            if (items.Count == 0)
                return null;

            Ship result = items[0];
            items.RemoveAt(0);
            return result;
        }

        public Ship FindByName(string name)
        {
            return items.Find(ship =>
                string.Equals(ship.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public bool RemoveByName(string name)
        {
            Ship ship = FindByName(name);
            if (ship == null)
                return false;

            items.Remove(ship);
            return true;
        }

        public void ReplaceByName(string name, Ship newShip)
        {
            int index = items.FindIndex(ship =>
                string.Equals(ship.Name, name, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
                throw new KeyNotFoundException("Корабль не найден.");

            items[index] = newShip;
        }

        public List<Ship> ToList()
        {
            return new List<Ship>(items);
        }

        public void ReplaceAll(IEnumerable<Ship> ships)
        {
            items.Clear();
            foreach (Ship ship in ships)
                items.Add(ship);
        }

        public bool Contains(Ship item) { return items.Contains(item); }
        public bool Remove(Ship item) { return items.Remove(item); }
        public void Clear() { items.Clear(); }
        public void CopyTo(Ship[] array, int arrayIndex) { items.CopyTo(array, arrayIndex); }
        public IEnumerator<Ship> GetEnumerator() { return items.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
    }
}
