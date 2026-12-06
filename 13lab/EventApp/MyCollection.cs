using System;
using System.Collections;
using System.Collections.Generic;
using ShipLibrary;

namespace EventApp
{
    // Базовая коллекция. Хранит элементы и предоставляет основные операции.
    public class MyCollection<T> : IEnumerable<T> where T : Ship
    {
        protected List<T> items = new List<T>();

        public int Length
        {
            get { return items.Count; }
        }

        public virtual T this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                return items[index];
            }
            set
            {
                if (index < 0 || index >= items.Count)
                    throw new ArgumentOutOfRangeException(nameof(index));
                items[index] = value;
            }
        }

        protected virtual T CreateRandomItem()
        {
            Ship ship;
            Random random = new Random(Guid.NewGuid().GetHashCode());

            switch (random.Next(3))
            {
                case 0: ship = new Steamboat(); break;
                case 1: ship = new Sailboat(); break;
                default: ship = new Corvette(); break;
            }

            ship.RandomInit();
            return (T)ship;
        }

        public virtual void AddDefaults()
        {
            for (int i = 0; i < 5; i++)
                items.Add(CreateRandomItem());
        }

        public virtual void Add(object[] objects)
        {
            foreach (object obj in objects)
            {
                if (!(obj is T))
                    throw new ArgumentException("Элемент имеет неподходящий тип.");

                items.Add((T)obj);
            }
        }

        public virtual bool Remove(int index)
        {
            if (index < 0 || index >= items.Count)
                return false;

            items.RemoveAt(index);
            return true;
        }

        public virtual void Sort()
        {
            items.Sort((a, b) => a.Displacement.CompareTo(b.Displacement));
        }

        public virtual void Clear()
        {
            items.Clear();
        }

        public IEnumerator<T> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            return "Количество элементов: " + Length;
        }
    }
}
