namespace Online_Furniture.Models
{
    public class LoadDeliveryStock
    {
        public int Id { get; set; }
        public int DeliveryBoyId { get; set; }
        public DateTime? StartTrip { get; set; }
        public DateTime? EndTrip { get; set;}

    }
}
