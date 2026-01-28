namespace Online_Furniture.Models
{
    public class StockMaster
    {
        public int Id { get; set; }
        public int PurchaseMasterId { get; set; }
        public int FurnitureId { get; set; }
        public int Qty { get; set; }
        public double CostPrice { get; set; }
        public double SalePrice { get; set; }
        public DateTime InwardDate { get; set; }
    }
}
