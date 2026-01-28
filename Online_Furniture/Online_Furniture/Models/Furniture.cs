namespace Online_Furniture.Models
{
    public class Furniture
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category? category { get; set; }
        public int CategoryId { get; set; }
        public string Material { get; set; }
        public string Color { get; set; }
        public string Dimension { get; set; }   
        public double Price { get; set; }   
        public double GST { get; set; }
        public  string HSNCode { get; set; }
        public double Discount { get; set; }
        public string? Description { get; set; }
    }
}
