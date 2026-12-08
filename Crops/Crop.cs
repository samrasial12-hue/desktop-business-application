namespace AgriculturalManagementSystem.Crops
{
    public class Crop
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
        public Crop()
        {
        }
        public Crop(string name, int quantity, float price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }
    }
}
