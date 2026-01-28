using Microsoft.EntityFrameworkCore;
using Online_Furniture.Models;
using System.Diagnostics;

namespace Online_Furniture.ApplicationContext
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
                
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Furniture> Furnitures { get; set; }
        public DbSet<FurnitureImages> FurnitureImages { get; set; }
        public DbSet<Vendor> Vendor { get; set; }
        public DbSet<PurchaseMaster> PurchaseMaster { get; set; }
        public DbSet<PurchasePayment> PurchasePayment { get; set; }
        public DbSet<AdminMaster> AdminMaster { get; set; }
        public DbSet<StockMaster> StockMaster { get; set; }
        public DbSet<DeliveryBoy> DeliveryBoy { get; set; }
		public DbSet<CustomerMaster> CustomerMaster { get; set; }
        public DbSet<Cart> Cart { get; set; }
		public DbSet<OrderMaster> OrderMaster { get; set; }
		public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<LoadDeliveryStock> LoadDeliveryStock { get; set; }
        public DbSet<OutForDelivery> OutForDelivery { get; set; }
        public DbSet<Delivered> Delivered { get; set; }
    }
}
