using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Infrastructure.Auth;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

public static class SeedData
{
    public static void Seed(this ModelBuilder modelBuilder)
    {
        var hashService = new HashService();
        var fixedSalt = new byte[16] { 0xD5, 0xD1, 0xDD, 0x24, 0x6F, 0xEB, 0x5B, 0x4D, 0x3A, 0xC7, 0x3C, 0xDF, 0x32, 0xDD, 0x9A, 0xE0 };
        var adminHash = hashService.Hash("123456", fixedSalt);
        var userHash = hashService.Hash("user123", fixedSalt);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = "cat1", Name = "FIRST CATEGORY", Description = "Electronic devices and accessories", IsActive = true },
            new Category { Id = "cat2", Name = "SECOND CATEGORY", Description = "Apparel and fashion items", IsActive = true }
        );

        modelBuilder.Entity<SubCategory>().HasData(
            new SubCategory { Id = "sub1", Name = "FIRST SUBCATEGORY", Description = "Mobile phones", CategoryId = "cat1", IsActive = true },
            new SubCategory { Id = "sub2", Name = "SECOND SUBCATEGORY", Description = "Portable computers", CategoryId = "cat1", IsActive = true },
            new SubCategory { Id = "sub3", Name = "THIRD SUBCATEGORY", Description = "Clothing for men", CategoryId = "cat2", IsActive = true }
        );

        modelBuilder.Entity<Reference>().HasData(
            new Reference { Id = "ref1", Name = "FIRST REFERENCE", Description = "Apple smartphones", SubCategoryId = "sub1", IsActive = true },
            new Reference { Id = "ref2", Name = "SECOND REFERENCE", Description = "Samsung smartphones", SubCategoryId = "sub1", IsActive = true },
            new Reference { Id = "ref3", Name = "THIRD REFERENCE", Description = "Lenovo laptops", SubCategoryId = "sub2", IsActive = true }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = "prod1", Code = "IPH15P", Name = "FIRST PRODUCT", Description = "Apple iPhone 15 Pro 256GB", ReferenceId = "ref1", UnitPrice = 1099.99m, CostPrice = 899.99m, MinStock = 5, IsActive = true, ImageProduct = "https://imgur.com/httwRAh.png" },

            new Product { Id = "prod2", Code = "SGS24", Name = "SECOND PRODUCT", Description = "Samsung Galaxy S24 128GB", ReferenceId = "ref2", UnitPrice = 799.99m, CostPrice = 649.99m, MinStock = 5, IsActive = true, ImageProduct = "https://imgur.com/VOdqZx6.png" },

            new Product { Id = "prod3", Code = "LT14G", Name = "THIRD PRODUCT", Description = "Lenovo ThinkPad X1 Carbon Gen 11", ReferenceId = "ref3", UnitPrice = 1599.99m, CostPrice = 1299.99m, MinStock = 3, IsActive = true, ImageProduct = "https://imgur.com/143j93g.png" }
        );

        modelBuilder.Entity<Stock>().HasData(
            new Stock { Id = "stk1", ProductId = "prod1", Quantity = 10 },
            new Stock { Id = "stk2", ProductId = "prod2", Quantity = 20 },
            new Stock { Id = "stk3", ProductId = "prod3", Quantity = 25 }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Email = "luis@mail.com", Name = "Admin", Password = adminHash.Hash, Salt = adminHash.Salt, Role = "Admin", CartId = 1, Address = "Admin Address", PhoneNumber = "650841201" }
        );

        modelBuilder.Entity<Cart>().HasData(
            new Cart { IdCart = 1, UserEmail = "luis@mail.com", TotalPrice = 0, Enabled = true }    
        );


    }
}
