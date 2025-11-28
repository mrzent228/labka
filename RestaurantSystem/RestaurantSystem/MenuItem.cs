namespace RestaurantSystem
{
    public abstract class MenuItem
    {
        public int Id { get; private set; }
        public string Name { get; protected set; }
        public decimal Price { get; protected set; }
        public string Category { get; protected set; }

        public MenuItem(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }

        public abstract string GetDescription();
    }
}
