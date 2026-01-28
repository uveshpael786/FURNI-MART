using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Furniture.Models
{
    [NotMapped]
    public class Param
    {
        public DateTime dtFrom { get; set; }
        public DateTime dtTo   { get; set; }
    }
}
