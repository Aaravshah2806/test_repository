using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NikeCloneApp.Data;
using NikeCloneApp.Models;

namespace NikeCloneApp.Services
{
    public class OrderService
    {
        public Order CreateOrderFromCart(int userId)
        {
            using var db = new NikeDbContext();
            var cartItems = db.CartItems.Include(ci => ci.Product).Where(ci => ci.UserId == userId).ToList();
            if (!cartItems.Any()) throw new InvalidOperationException("Cart is empty");

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                Total = cartItems.Sum(i => (i.Product?.Price ?? 0m) * i.Quantity)
            };
            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var ci in cartItems)
            {
                var item = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = ci.Product?.Price ?? 0m
                };
                db.OrderItems.Add(item);
            }

            db.CartItems.RemoveRange(cartItems);
            db.SaveChanges();

            db.Entry(order).Collection(o => o.Items).Load();
            foreach (var item in order.Items)
            {
                db.Entry(item).Reference(oi => oi.Product).Load();
            }
            return order;
        }

        public List<Order> GetOrdersForUser(int userId)
        {
            using var db = new NikeDbContext();
            return db.Orders.Include(o => o.Items).ThenInclude(i => i.Product).Where(o => o.UserId == userId).OrderByDescending(o => o.OrderDate).ToList();
        }
    }
}
