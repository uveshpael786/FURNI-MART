using Microsoft.EntityFrameworkCore.Metadata;

namespace Online_Furniture.Models
{
	public class Cart
	{
        public int Id{ get; set; }
        public  int FurnitureId { get; set; }
        public int CustomerMasterId { get; set; }
        public int Qty { get; set; }
    }
}
