namespace Online_Furniture.Models
{
    public class PurchaseMaster
    {
        public int Id { get; set; }
        public int VendorId { get; set; }
        public string BillNo { get; set; }
        public double GrossAmt { get; set; }
        public double GstAmt { get; set; }
        public DateTime BillDate { get; set; }
        public string Remarks { get; set; }
        public string GstType { get; set; }
    }
}
