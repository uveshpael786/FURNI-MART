namespace Online_Furniture.Models
{
    public class PurchasePayment
    {
        public int Id{ get; set; }
        public int PurchaseMasterId { get; set; }
        public double Amount { get; set; }
        public string PaymentMode { get; set; }
        public string? RefNo { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
