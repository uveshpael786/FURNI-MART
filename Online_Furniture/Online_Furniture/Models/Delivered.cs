namespace Online_Furniture.Models
{
    public class Delivered
    {
        public int Id { get; set; }
        public int OrderMasterId { get; set; }
        public int LoadDeliveryStockId{ get; set; }
        public string Photo { get; set; }
        public DateTime DeliveryDate { get; set; }
    }
}
