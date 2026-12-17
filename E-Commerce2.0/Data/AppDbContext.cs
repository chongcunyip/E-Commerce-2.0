using E_Commerce2._0.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce2._0.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
           
        }

        public DbSet<Admin> Admins { get; set; }

        public DbSet<Seller> Sellers { get; set; }
        
        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<TransactionHistory> TransactionHistory { get; set; }

        public DbSet<ProductImage> productImages { get; set; }

        public DbSet<WishList> WishList { get; set; }

        

        //这个是一个链式调用(Method Chaining) 为了方便选取Status

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder //选表：EFCore的“施工图纸管理器”，它负责告诉数据库应该长什么样
                .Entity<User>()//选列：要配置<User>这个表
                .Property(x => x.UserStatus)//在这个表里，要配置OrderStatus这个属性 (字段)
                .HasConversion<string>();//把这个属性转换成字符串(string)存进数据库

            modelBuilder 
                .Entity<Product>()
                .Property(p => p.ProductStatus)
                .HasConversion<string>();



            modelBuilder
                .Entity<Order>()
                .Property(e => e.OrderStatus)
                .HasConversion<string>();

            //原理是“值转换(Value Conversion)”
            //Enum枚举 本质上是数学(Integer),如果不写
            //.HasConversion<string>()。EFCore会直接把枚举背后的数字存进数据库
        }
    }

    
}
