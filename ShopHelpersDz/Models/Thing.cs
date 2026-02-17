namespace ShopHelpersDz.Models
{
    public class Thing
    {
        public static int IdCounter = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }

        public Thing()
        {
        }

        public Thing(string name, string description, int price)
        {
            Id = IdCounter++;
            Name = name;
            Description = description;
            Price = price;
        }
    }
}
