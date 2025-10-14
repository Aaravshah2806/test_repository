using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NikeCloneApp.Models;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Forms
{
    public class ProductForm : Form
    {
        private readonly int _productId;
        private Product? _product;

        private readonly PictureBox _image = new PictureBox();
        private readonly Label _name = new Label();
        private readonly Label _price = new Label();
        private readonly TextBox _description = new TextBox();
        private readonly ComboBox _size = new ComboBox();
        private readonly ComboBox _color = new ComboBox();
        private readonly NumericUpDown _quantity = new NumericUpDown();
        private readonly Button _addToCart = new Button();

        private readonly TabControl _tabs = new TabControl();
        private readonly TabPage _specsTab = new TabPage("Specs");
        private readonly TabPage _reviewsTab = new TabPage("Reviews");

        public ProductForm(int productId)
        {
            _productId = productId;
            Text = "Product Details";
            Width = 900;
            Height = 650;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            BuildLayout();
            LoadProduct();
        }

        private void BuildLayout()
        {
            var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 360));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _image.Dock = DockStyle.Fill;
            _image.SizeMode = PictureBoxSizeMode.Zoom;
            _image.BackColor = Color.White;

            var rightPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
            _name.Font = new Font("Arial", 18, FontStyle.Bold);
            _name.AutoSize = true;

            _price.Font = new Font("Arial", 16, FontStyle.Bold);
            _price.ForeColor = Color.FromArgb(200, 0, 0);
            _price.AutoSize = true;

            _description.Multiline = true;
            _description.ReadOnly = true;
            _description.BorderStyle = BorderStyle.None;
            _description.BackColor = Color.White;
            _description.Height = 100;

            _size.DropDownStyle = ComboBoxStyle.DropDownList;
            _color.DropDownStyle = ComboBoxStyle.DropDownList;

            _quantity.Minimum = 1;
            _quantity.Maximum = 99;
            _quantity.Value = 1;

            _addToCart.Text = "Add to Cart";
            _addToCart.BackColor = Color.Black;
            _addToCart.ForeColor = Color.White;
            _addToCart.FlatStyle = FlatStyle.Flat;
            _addToCart.Height = 40;
            _addToCart.Click += AddToCart_Click;

            var formLayout = new TableLayoutPanel { Dock = DockStyle.Top, RowCount = 8, ColumnCount = 2, Height = 280 };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            formLayout.Controls.Add(new Label { Text = "Name", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 0);
            formLayout.Controls.Add(_name, 1, 0);
            formLayout.Controls.Add(new Label { Text = "Price", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 1);
            formLayout.Controls.Add(_price, 1, 1);
            formLayout.Controls.Add(new Label { Text = "Description", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 2);
            formLayout.Controls.Add(_description, 1, 2);
            formLayout.Controls.Add(new Label { Text = "Size", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 3);
            formLayout.Controls.Add(_size, 1, 3);
            formLayout.Controls.Add(new Label { Text = "Color", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 4);
            formLayout.Controls.Add(_color, 1, 4);
            formLayout.Controls.Add(new Label { Text = "Quantity", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 5);
            formLayout.Controls.Add(_quantity, 1, 5);
            formLayout.Controls.Add(_addToCart, 1, 6);

            rightPanel.Controls.Add(formLayout);

            _tabs.Dock = DockStyle.Fill;
            _specsTab.Controls.Add(new Label { Text = "Product specs and materials info.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
            _reviewsTab.Controls.Add(new Label { Text = "Customer reviews coming soon.", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
            _tabs.TabPages.Add(_specsTab);
            _tabs.TabPages.Add(_reviewsTab);

            main.Controls.Add(_image, 0, 0);
            main.SetRowSpan(_image, 2);
            main.Controls.Add(rightPanel, 1, 0);
            main.Controls.Add(_tabs, 1, 1);

            Controls.Add(main);
        }

        private void LoadProduct()
        {
            var ps = new ProductService();
            _product = ps.GetProductById(_productId);
            if (_product == null)
            {
                MessageBox.Show("Product not found");
                Close();
                return;
            }

            _name.Text = _product.Name;
            _price.Text = string.Format("${0:0.00}", _product.Price);
            _description.Text = _product.Description;

            if (!string.IsNullOrWhiteSpace(_product.SizeOptionsCsv))
            {
                foreach (var s in _product.SizeOptionsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    _size.Items.Add(s);
                }
                if (_size.Items.Count > 0) _size.SelectedIndex = 0;
            }

            if (!string.IsNullOrWhiteSpace(_product.ColorOptionsCsv))
            {
                foreach (var c in _product.ColorOptionsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    _color.Items.Add(c);
                }
                if (_color.Items.Count > 0) _color.SelectedIndex = 0;
            }

            _image.ImageLocation = _product.ImageUrl;
            _image.LoadAsync();
        }

        private void AddToCart_Click(object? sender, EventArgs e)
        {
            if (_product == null) return;
            if (!Session.IsAuthenticated)
            {
                MessageBox.Show("Please login to add items to your cart.");
                return;
            }

            try
            {
                var cart = new CartService();
                cart.AddToCart(Session.CurrentUser!.Id, _product.Id, (int)_quantity.Value);
                MessageBox.Show("Added to cart.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add to cart: {ex.Message}");
            }
        }
    }
}
