namespace Online_Furniture.Models
{
	public class OrderMaster
	{
        public int Id { get; set; }
        public int CustomerMasterId { get; set; }
        public  double Total { get; set; }
        public string PaymentMode { get; set; }
        public string RefNo { get; set; }
        public double Gst{ get; set; }
        public double NetTotal { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
    }
}
