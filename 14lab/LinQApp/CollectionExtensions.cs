using System;
using System.Collections.Generic;
using System.Linq;

namespace LinQApp
{
    // Методы расширения принимают делегаты, задающие правила обработки.
    public static class CollectionExtensions
    {
        // Выборка по условию.
        public static List<T> Filter<T>(this MyNewCollection<T> collection,
            Func<T, bool> predicate)
        {
            return collection.Where(predicate).ToList();
        }

        // Агрегирование: selector извлекает число, aggregate задаёт операцию.
        public static double AggregateValue<T>(this MyNewCollection<T> collection,
            Func<T, double> selector,
            Func<IEnumerable<double>, double> aggregate)
        {
            return aggregate(collection.Select(selector));
        }

        // Сортировка по выбранному свойству.
        public static List<T> SortBy<T, TKey>(this MyNewCollection<T> collection,
            Func<T, TKey> selector, bool ascending = true)
        {
            return ascending
                ? collection.OrderBy(selector).ToList()
                : collection.OrderByDescending(selector).ToList();
        }

        // Группировка по ключу, который задаёт делегат.
        public static IEnumerable<IGrouping<TKey, T>> GroupByKey<T, TKey>(
            this MyNewCollection<T> collection, Func<T, TKey> selector)
        {
            return collection.GroupBy(selector);
        }
    }
}
