namespace Online_Furniture.Models
{
	public class OrderDetail
	{
        public int Id { get; set; }
        public int OrderMasterId { get; set; }
        public  int FurnitureId { get; set; }
        public double Price { get; set; }
        public  double Gst { get; set; }
        public double NetAmount { get; set; }
        public int  Qty{ get; set; }
        public double Discount { get; set; }
    }
}
