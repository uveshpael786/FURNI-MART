using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Furniture.Models
{
    [NotMapped]
    public class ConfirmOrder
    {
        public int CustomerMasterId { get; set; }
        public double? Total { get; set; }
        public double? GST { get; set; }
        public double? NetTotal { get; set; }
        public string? PaymentId { get; set; }
    }
}
