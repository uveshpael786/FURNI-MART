namespace Online_Furniture.Models
{
    public class DeliveryBoy
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string ContactNo { get; set; }
        public string Email { get; set; }
        public  string DrivingLiscenseNo { get; set; }
        public DateTime LiscenseExpiry { get; set; }
        public string VehicleNo { get; set; }
        public string VehicleName { get; set; }
        public string Status { get; set; }
    }
}
