using RestaurantSystem;
using System;

namespace RestaurantSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            var restaurant = new Restaurant();

            
            restaurant.AddMenuItem(new Dish(10, "Пiца Маргарита", 180, "Основна страва", false));
            restaurant.AddMenuItem(new Dish(11, "Паста Болоньєзе", 195, "Основна страва", false));
            restaurant.AddMenuItem(new Drink(12, "Еспресо", 65, "Напiй", 60, false));
            restaurant.AddMenuItem(new Drink(13, "Сiк яблучний", 50, "Напiй", 300, false));

            restaurant.PrintMenu();

            
            var order = restaurant.CreateOrder(501, 21); 

            var pizza = restaurant.FindByName("Пiца Маргарита");
            var juice = restaurant.FindByName("Сiк яблучний");

            order.AddItem(pizza);
            order.AddItem(juice);

            Console.WriteLine($"Поточна сума замовлення: {order.GetTotalPrice()} грн\n");

            Console.WriteLine($"Статус замовлення: {order.Status}");
            order.ChangeStatus(OrderStatus.InProgress);
            order.ChangeStatus(OrderStatus.Ready);
            order.ChangeStatus(OrderStatus.Paid);

            Console.WriteLine();
            restaurant.PrintOrders();

            Console.WriteLine("\nНатиснiть клавiшу для виходу...");
            Console.ReadKey();
        }
    }
}
