using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Furniture.Models
{
	public class CustomerMaster
	{
		public int Id{ get; set; }
        public string? FullName { get; set; }
        public string? ContactNo { get; set; }
		public string? AltContactNo { get; set; }
		public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? City { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        [NotMapped]
        public string? oldPassword { get; set; }
        public string? Area { get; set; }
    }
}
