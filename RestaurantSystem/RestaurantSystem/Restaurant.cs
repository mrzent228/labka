using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystem
{
    public class Restaurant
    {
        private readonly List<MenuItem> _menu = new();
        private readonly List<Order> _orders = new();

        public void AddMenuItem(MenuItem item) => _menu.Add(item);

        public void PrintMenu()
        {
            Console.WriteLine("--- МЕНЮ РЕСТОРАНУ ---");
            foreach (var item in _menu)
            {
                Console.WriteLine($"{item.Id}. {item.GetDescription()} - {item.Price} грн");
            }
            Console.WriteLine("-----------------------\n");
        }

        public MenuItem FindByName(string name)
        {
            return _menu.FirstOrDefault(m =>
                m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public Order CreateOrder(int id, int tableNumber)
        {
            var order = new Order(id, tableNumber);
            _orders.Add(order);
            Console.WriteLine($"Створено замовлення: ID={id}, Стiл={tableNumber}");
            return order;
        }

        public void PrintOrders()
        {
            Console.WriteLine("--- УСI ЗАМОВЛЕННЯ ---");
            foreach (var order in _orders)
                Console.WriteLine(order);
        }
    }
}
