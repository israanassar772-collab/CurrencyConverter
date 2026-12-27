using System;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public static class FavoritesStore
    {
        private static readonly List<Tuple<string, string>> _items =
            new List<Tuple<string, string>>();

        public static IReadOnlyList<Tuple<string, string>> Items
        {
            get { return _items; }
        }

        public static bool Add(string from, string to)
        {
            foreach (Tuple<string, string> pair in _items)
                if (pair.Item1 == from && pair.Item2 == to)
                    return false;

            _items.Add(Tuple.Create(from, to));
            return true;
        }

        public static void RemoveAt(int index)
        {
            _items.RemoveAt(index);
        }

        public static void Clear()
        {
            _items.Clear();
        }
    }
}