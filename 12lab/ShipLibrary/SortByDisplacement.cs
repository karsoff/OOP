using System;
using System.Collections;

namespace ShipLibrary
{
    // Дополнительный критерий сортировки и бинарного поиска — водоизмещение.
    public class SortByDisplacement : IComparer
    {
        public int Compare(object x, object y)
        {
            Ship first = x as Ship;
            Ship second = y as Ship;

            if (first == null || second == null)
                throw new ArgumentException("Сравнивать можно только объекты Ship.");

            return first.Displacement.CompareTo(second.Displacement);
        }
    }
}
