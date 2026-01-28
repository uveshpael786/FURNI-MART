namespace Online_Furniture.Models
{
    public class OutForDelivery
    {
        public int Id { get; set; }
        public int LoadDeliveryStockId { get; set; }
        public int? OrderMasterId { get; set; }
    }
}
