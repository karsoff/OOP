using System.Collections;
using System.Collections.Generic;

namespace LinQApp
{
    // Собственная обобщенная коллекция, используемая во второй части работы.
    public class MyNewCollection<T> : IEnumerable<T>
    {
        private List<T> items = new List<T>();

        public int Length { get { return items.Count; } }

        public void Add(T item) { items.Add(item); }

        public IEnumerator<T> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
