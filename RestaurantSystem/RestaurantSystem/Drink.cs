namespace RestaurantSystem
{
    public class Drink : MenuItem
    {
        public int Volume { get; private set; }
        public bool IsAlcoholic { get; private set; }

        public Drink(int id, string name, decimal price, string category, int volume, bool isAlcoholic)
            : base(id, name, price, category)
        {
            Volume = volume;
            IsAlcoholic = isAlcoholic;
        }

        public override string GetDescription()
        {
            string alcohol = IsAlcoholic ? "алкогольний" : "без алкоголю";
            return $"{Name} ({Volume} мл, {alcohol})";
        }
    }
}
