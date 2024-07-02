using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure
{
    public class RestaurantDBContext : DbContext
    {
        public RestaurantDBContext(DbContextOptions<RestaurantDBContext> options) : base(options)
        {

        }
        

        public DbSet<UserAuth> userAuths { get; set; }
        public DbSet<Department> departments {  get; set; }
        public DbSet<Waiter> waiters { get; set; }
        public DbSet<Table> tables { get; set; }
        public DbSet<ItemCategory> itemCategories { get; set; }
        public DbSet<Item> items { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserAuth>().HasNoKey();
            //modelBuilder.Entity<UserAuth>().ToTable("UserAuth");
            modelBuilder.Entity<Department>().ToTable("Master_Department");
            modelBuilder.Entity<Waiter>().ToTable("Master_Waiter");
            modelBuilder.Entity<Table>().ToTable("Master_Table");
            modelBuilder.Entity<ItemCategory>().ToTable("Master_ItemCategory");
            modelBuilder.Entity<Item>().ToTable("Master_Item");
        }
    }
}
