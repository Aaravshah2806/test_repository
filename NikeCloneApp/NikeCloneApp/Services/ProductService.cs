using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NikeCloneApp.Data;
using NikeCloneApp.Models;

namespace NikeCloneApp.Services
{
    public class ProductService
    {
        public List<Product> GetAllProducts()
        {
            using var db = new NikeDbContext();
            return db.Products.Include(p => p.Category).OrderBy(p => p.Name).ToList();
        }

        public List<Category> GetAllCategories()
        {
            using var db = new NikeDbContext();
            return db.Categories.OrderBy(c => c.Name).ToList();
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            using var db = new NikeDbContext();
            return db.Products.Where(p => p.CategoryId == categoryId).Include(p => p.Category).OrderBy(p => p.Name).ToList();
        }

        public List<Product> SearchProducts(string query)
        {
            using var db = new NikeDbContext();
            query = query?.Trim().ToLower() ?? string.Empty;
            return db.Products
                .Include(p => p.Category)
                .Where(p => p.Name.ToLower().Contains(query) || p.Description.ToLower().Contains(query) || p.Category!.Name.ToLower().Contains(query))
                .OrderBy(p => p.Name)
                .ToList();
        }

        public Product? GetProductById(int id)
        {
            using var db = new NikeDbContext();
            return db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
        }

        public Product AddOrUpdateProduct(Product product)
        {
            using var db = new NikeDbContext();
            if (product.Id == 0)
            {
                db.Products.Add(product);
            }
            else
            {
                db.Products.Update(product);
            }
            db.SaveChanges();
            return product;
        }

        public void DeleteProduct(int id)
        {
            using var db = new NikeDbContext();
            var prod = db.Products.FirstOrDefault(p => p.Id == id);
            if (prod != null)
            {
                db.Products.Remove(prod);
                db.SaveChanges();
            }
        }
    }
}
