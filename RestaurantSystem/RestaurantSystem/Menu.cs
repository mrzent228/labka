using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystem
{
    public class Menu
    {
        private readonly List<MenuItem> _items = new List<MenuItem>();

        public IReadOnlyList<MenuItem> Items => _items;

        public void AddItem(MenuItem item)
        {
            _items.Add(item);
        }

        public IEnumerable<MenuItem> SearchByName(string fragment)
        {
            return _items.Where(i =>
                i.Name.Contains(fragment, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<MenuItem> SearchByCategory(string category)
        {
            return _items.Where(i =>
                i.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        public void PrintMenu()
        {
            Console.WriteLine("--- МЕНЮ РЕСТОРАНУ ---");

            int index = 1;
            foreach (var item in _items)
            {
                Console.WriteLine($"{index}. {item.GetDescription()} - {item.Price} грн");
                index++;
            }

            Console.WriteLine("-----------------------");
        }
    }
}
