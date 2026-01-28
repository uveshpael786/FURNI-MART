namespace Online_Furniture.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int FurnitureId { get; set; }
        public int CustomerMasterId { get; set; }
        public string Comments { get; set; }
        public int Ratings { get; set; }
        public DateTime EntryDate { get; set; } = System.DateTime.Today.Date;
    }
}
