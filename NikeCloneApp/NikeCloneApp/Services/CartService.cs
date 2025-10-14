using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NikeCloneApp.Data;
using NikeCloneApp.Models;

namespace NikeCloneApp.Services
{
    public class CartService
    {
        public List<CartItem> GetCartForUser(int userId)
        {
            using var db = new NikeDbContext();
            return db.CartItems.Include(ci => ci.Product).Where(ci => ci.UserId == userId).ToList();
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            if (quantity <= 0) quantity = 1;
            using var db = new NikeDbContext();
            var item = db.CartItems.FirstOrDefault(ci => ci.UserId == userId && ci.ProductId == productId);
            if (item == null)
            {
                item = new CartItem { UserId = userId, ProductId = productId, Quantity = quantity };
                db.CartItems.Add(item);
            }
            else
            {
                item.Quantity += quantity;
                db.CartItems.Update(item);
            }
            db.SaveChanges();
        }

        public void UpdateQuantity(int cartItemId, int quantity)
        {
            using var db = new NikeDbContext();
            var item = db.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                item.Quantity = quantity <= 0 ? 1 : quantity;
                db.SaveChanges();
            }
        }

        public void RemoveItem(int cartItemId)
        {
            using var db = new NikeDbContext();
            var item = db.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (item != null)
            {
                db.CartItems.Remove(item);
                db.SaveChanges();
            }
        }

        public decimal CalculateSubtotal(int userId)
        {
            using var db = new NikeDbContext();
            var items = db.CartItems.Include(ci => ci.Product).Where(ci => ci.UserId == userId).ToList();
            return items.Sum(i => (i.Product?.Price ?? 0m) * i.Quantity);
        }

        public void ClearCart(int userId)
        {
            using var db = new NikeDbContext();
            var items = db.CartItems.Where(ci => ci.UserId == userId).ToList();
            db.CartItems.RemoveRange(items);
            db.SaveChanges();
        }
    }
}
