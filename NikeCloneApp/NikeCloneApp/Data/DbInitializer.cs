using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NikeCloneApp.Models;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Data
{
    public static class DbInitializer
    {
        public static void EnsureSeeded()
        {
            using var context = new NikeDbContext();
            context.Database.EnsureCreated();

            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Id = 1, Name = "Men Shoes" },
                    new Category { Id = 2, Name = "Women Shoes" },
                    new Category { Id = 3, Name = "Kids Shoes" },
                    new Category { Id = 4, Name = "Men Apparel" },
                    new Category { Id = 5, Name = "Women Apparel" }
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            if (!context.Products.Any())
            {
                var products = new[]
                {
                    new Product { Id = 1, Name = "Air Jordan 1 Retro", Description = "Classic high-top sneaker.", Price = 150m, ImageUrl = "https://via.placeholder.com/400x300?text=Air+Jordan+1", CategoryId = 1, SizeOptionsCsv = "7,8,9,10,11,12", ColorOptionsCsv = "Black,Red,White" },
                    new Product { Id = 2, Name = "Nike Air Max 270", Description = "Lightweight with air cushioning.", Price = 130m, ImageUrl = "https://via.placeholder.com/400x300?text=Air+Max+270", CategoryId = 1, SizeOptionsCsv = "7,8,9,10,11,12", ColorOptionsCsv = "Black,Blue,White" },
                    new Product { Id = 3, Name = "Nike Pegasus 40", Description = "Everyday running shoe.", Price = 120m, ImageUrl = "https://via.placeholder.com/400x300?text=Pegasus+40", CategoryId = 2, SizeOptionsCsv = "6,7,8,9,10,11", ColorOptionsCsv = "Pink,White,Gray" },
                    new Product { Id = 4, Name = "Nike Dunk Low", Description = "Casual skate-inspired.", Price = 110m, ImageUrl = "https://via.placeholder.com/400x300?text=Dunk+Low", CategoryId = 1, SizeOptionsCsv = "7,8,9,10,11", ColorOptionsCsv = "Black,White,Grey" },
                    new Product { Id = 5, Name = "Nike Blazer Mid 77", Description = "Vintage basketball style.", Price = 100m, ImageUrl = "https://via.placeholder.com/400x300?text=Blazer+Mid+77", CategoryId = 2, SizeOptionsCsv = "6,7,8,9,10", ColorOptionsCsv = "White,Green" },
                    new Product { Id = 6, Name = "Kids Revolution 6", Description = "Comfort for young runners.", Price = 60m, ImageUrl = "https://via.placeholder.com/400x300?text=Revolution+6+Kids", CategoryId = 3, SizeOptionsCsv = "1,2,3,4,5", ColorOptionsCsv = "Blue,Red" },
                    new Product { Id = 7, Name = "Men Club Fleece Hoodie", Description = "Soft and warm hoodie.", Price = 65m, ImageUrl = "https://via.placeholder.com/400x300?text=Men+Hoodie", CategoryId = 4, SizeOptionsCsv = "S,M,L,XL", ColorOptionsCsv = "Black,Gray" },
                    new Product { Id = 8, Name = "Men Dri-FIT Tee", Description = "Moisture-wicking t-shirt.", Price = 35m, ImageUrl = "https://via.placeholder.com/400x300?text=Men+Tee", CategoryId = 4, SizeOptionsCsv = "S,M,L,XL", ColorOptionsCsv = "White,Black" },
                    new Product { Id = 9, Name = "Women One Leggings", Description = "Versatile and supportive.", Price = 50m, ImageUrl = "https://via.placeholder.com/400x300?text=Women+Leggings", CategoryId = 5, SizeOptionsCsv = "XS,S,M,L", ColorOptionsCsv = "Black,Blue" },
                    new Product { Id = 10, Name = "Women Sports Bra", Description = "Medium support.", Price = 40m, ImageUrl = "https://via.placeholder.com/400x300?text=Sports+Bra", CategoryId = 5, SizeOptionsCsv = "XS,S,M,L", ColorOptionsCsv = "Pink,Black" },
                    new Product { Id = 11, Name = "Air Jordan 4", Description = "Iconic design with cushioning.", Price = 200m, ImageUrl = "https://via.placeholder.com/400x300?text=Air+Jordan+4", CategoryId = 1, SizeOptionsCsv = "7,8,9,10,11,12", ColorOptionsCsv = "Black,Red,White" },
                    new Product { Id = 12, Name = "Nike Air Force 1", Description = "Timeless classic.", Price = 100m, ImageUrl = "https://via.placeholder.com/400x300?text=Air+Force+1", CategoryId = 1, SizeOptionsCsv = "7,8,9,10,11,12", ColorOptionsCsv = "White,Black" },
                    new Product { Id = 13, Name = "Women Vaporfly 3", Description = "Race day performance.", Price = 200m, ImageUrl = "https://via.placeholder.com/400x300?text=Vaporfly+3", CategoryId = 2, SizeOptionsCsv = "6,7,8,9,10,11", ColorOptionsCsv = "Pink,Green" },
                    new Product { Id = 14, Name = "Kids Team Hoodie", Description = "Cozy pullover.", Price = 45m, ImageUrl = "https://via.placeholder.com/400x300?text=Kids+Hoodie", CategoryId = 3, SizeOptionsCsv = "XS,S,M,L", ColorOptionsCsv = "Red,Blue" },
                    new Product { Id = 15, Name = "Men Running Shorts", Description = "Lightweight running shorts.", Price = 40m, ImageUrl = "https://via.placeholder.com/400x300?text=Running+Shorts", CategoryId = 4, SizeOptionsCsv = "S,M,L,XL", ColorOptionsCsv = "Black,Blue" }
                };
                context.Products.AddRange(products);
                context.SaveChanges();
            }

            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Id = 1,
                    Email = "admin@example.com",
                    PasswordHash = PasswordHasher.HashPassword("Admin123!"),
                    Role = "Admin"
                };
                var user = new User
                {
                    Id = 2,
                    Email = "user@example.com",
                    PasswordHash = PasswordHasher.HashPassword("User123!"),
                    Role = "User"
                };
                context.Users.AddRange(admin, user);
                context.SaveChanges();
            }
        }
    }
}
