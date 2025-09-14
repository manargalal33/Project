using Microsoft.EntityFrameworkCore;
using MyProject.Models;

namespace MyProject.MyContext

{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=.;Database=ITI_FinalProject2;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var users = new List<User>()
            {
                new User {  UserId = 1 , FirstName = "Manar" , LastName ="Galal" , Email ="manargalal@gmail.com" ,Password = "123456"},
                 new User {  UserId = 2 , FirstName = "Moaz" , LastName ="Galal" , Email ="moazgalal@gmail.com" ,Password = "69532"},
                 new User {  UserId = 3, FirstName = "Shahd" , LastName ="Galal" , Email ="shahdgalal@gmail.com" ,Password = "258258"},
                 new User {  UserId = 4, FirstName = "Sama" , LastName ="Galal" , Email ="samagalal@gmail.com" ,Password = "123456987"},
            };
            var categories = new List<Category>()
            {
                new Category {  CategoryId = 1 , Name = "uhk" ,Description = "asdjll;" },
                 new Category {  CategoryId = 2 , Name = ";liu" ,Description = "kkkkjjjhgf" },
                new Category {  CategoryId = 3, Name = "chy" ,Description = "qetyujhfsa" },
               new Category {  CategoryId = 4, Name = "ihn" ,Description = "kjhfssmiu" },
            };

            var products = new List<Product>()
            {
                new Product { ProductId = 1,Title = "Smartphone X10" , CategoryId = 1,ImagePath = "images/smartphone.jpg", Description = "Latest smartphone with advanced features", Quantity = 1234, Price = 10 },
                new Product { ProductId = 2,Title = "Laptop" , CategoryId = 2,ImagePath = "images/Laptop.jpg", Description = "plkfdlsdcnm", Quantity = 1234, Price = 10.00m },
                new Product { ProductId = 3,Title = "Ipad" , CategoryId = 3,ImagePath = "images/Ipad.jpg", Description = "uiwlasoikdpzxp", Quantity = 1234, Price = 50.00m },
                new Product { ProductId = 4,Title = "Smartwatch" , CategoryId = 4,ImagePath = "images/Smartwatch.jpg", Description = "uekskaujdkxpoz", Quantity = 1234, Price = 30.00m },
                new Product { ProductId = 5,Title = "T-shirt" , CategoryId = 1,ImagePath = "images/T-shirt.jpg", Description = "ialsjdmzkjbsd", Quantity = 1234, Price = 80.00m },
                new Product { ProductId = 6,Title = "Jeans" , CategoryId = 3,ImagePath = "images/Jeans.jpg", Description = "khwkedsnolwka", Quantity = 1234, Price = 40.00m },
                new Product { ProductId = 7,Title = "Sports Shorts" , CategoryId = 2,ImagePath = "images/Sports Shorts.jpg", Description = "Lightweight sports shorts", Quantity = 1234, Price = 90.00m },
                new Product { ProductId = 8,Title = "Bluetooth Speaker" , CategoryId = 1,ImagePath = "images/Bluetooth Speaker.jpg", Description = "kwdsoxljjdkc", Quantity = 1234, Price = 70.00m },

                };

            modelBuilder
                .Entity<User>()
                .HasData(users);

            modelBuilder
               .Entity<Category>()
               .HasData(categories);

            modelBuilder
                .Entity<Product>()
                .HasData(products);

            base.OnModelCreating(modelBuilder);
        }
        #region Tables
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        #endregion


        //
        //
        //

    }
}

