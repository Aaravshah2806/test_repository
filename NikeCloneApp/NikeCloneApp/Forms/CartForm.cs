using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Forms
{
    public class CartForm : Form
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _subtotalLabel = new Label();
        private readonly Button _checkoutButton = new Button();

        private readonly CartService _cartService = new CartService();
        private readonly OrderService _orderService = new OrderService();

        public CartForm()
        {
            Text = "Your Cart";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            BuildLayout();
            LoadCart();
        }

        private void BuildLayout()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;

            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Product", DataPropertyName = "ProductName", ReadOnly = true, Width = 300 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", ReadOnly = true, Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Quantity", DataPropertyName = "Quantity", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = "Total", ReadOnly = true, Width = 100 });
            var removeButton = new DataGridViewButtonColumn { HeaderText = "", Text = "Remove", UseColumnTextForButtonValue = true, Width = 80 };
            _grid.Columns.Add(removeButton);

            _grid.CellContentClick += Grid_CellContentClick;
            _grid.CellEndEdit += Grid_CellEndEdit;

            var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 60, Padding = new Padding(16) };
            _subtotalLabel.Dock = DockStyle.Left;
            _subtotalLabel.Font = new Font("Arial", 12, FontStyle.Bold);

            _checkoutButton.Text = "Checkout";
            _checkoutButton.Dock = DockStyle.Right;
            _checkoutButton.Width = 120;
            _checkoutButton.BackColor = Color.Black;
            _checkoutButton.ForeColor = Color.White;
            _checkoutButton.FlatStyle = FlatStyle.Flat;
            _checkoutButton.Click += CheckoutButton_Click;

            bottomPanel.Controls.Add(_subtotalLabel);
            bottomPanel.Controls.Add(_checkoutButton);

            Controls.Add(_grid);
            Controls.Add(bottomPanel);
        }

        private void LoadCart()
        {
            if (!Session.IsAuthenticated)
            {
                MessageBox.Show("Please login to view your cart.");
                Close();
                return;
            }
            var userId = Session.CurrentUser!.Id;
            var items = _cartService.GetCartForUser(userId)
                .Select(ci => new RowModel
                {
                    CartItemId = ci.Id,
                    ProductName = ci.Product?.Name ?? "",
                    Price = ci.Product?.Price ?? 0m,
                    Quantity = ci.Quantity,
                })
                .ToList();
            foreach (var it in items) it.Total = it.Price * it.Quantity;
            _grid.DataSource = items;
            UpdateSubtotal();
        }

        private void UpdateSubtotal()
        {
            var subtotal = (_grid.DataSource as System.Collections.Generic.List<RowModel>)?.Sum(i => i.Total) ?? 0m;
            _subtotalLabel.Text = $"Subtotal: ${subtotal:0.00}";
        }

        private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var list = _grid.DataSource as System.Collections.Generic.List<RowModel>;
            if (list == null) return;
            var row = list[e.RowIndex];
            if (row.Quantity < 1) row.Quantity = 1;
            row.Total = row.Price * row.Quantity;

            try
            {
                _cartService.UpdateQuantity(row.CartItemId, row.Quantity);
                _grid.Refresh();
                UpdateSubtotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update quantity: {ex.Message}");
            }
        }

        private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_grid.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var list = _grid.DataSource as System.Collections.Generic.List<RowModel>;
                if (list == null) return;
                var row = list[e.RowIndex];
                try
                {
                    _cartService.RemoveItem(row.CartItemId);
                    list.RemoveAt(e.RowIndex);
                    _grid.DataSource = null;
                    _grid.DataSource = list;
                    UpdateSubtotal();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to remove item: {ex.Message}");
                }
            }
        }

        private void CheckoutButton_Click(object? sender, EventArgs e)
        {
            try
            {
                var order = _orderService.CreateOrderFromCart(Session.CurrentUser!.Id);
                var message = $"Order #{order.Id}\nDate: {order.OrderDate}\nItems: {order.Items.Count}\nTotal: ${order.Total:0.00}";
                MessageBox.Show(message, "Order Placed");
                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Checkout failed: {ex.Message}");
            }
        }

        private class RowModel
        {
            public int CartItemId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal Total { get; set; }
        }
    }
}
