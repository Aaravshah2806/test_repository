using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using NikeCloneApp.Models;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Controls
{
    public class ProductCard : UserControl
    {
        private readonly PictureBox _image = new PictureBox();
        private readonly Label _name = new Label();
        private readonly Label _price = new Label();
        private readonly Button _addToCart = new Button();

        private Product? _product;
        public event EventHandler<Product>? ProductClicked;

        public ProductCard()
        {
            Height = 260;
            Width = 200;
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = Color.White;

            _image.Dock = DockStyle.Top;
            _image.Height = 140;
            _image.SizeMode = PictureBoxSizeMode.Zoom;
            _image.Cursor = Cursors.Hand;
            _image.Click += (s, e) => { if (_product != null) ProductClicked?.Invoke(this, _product); };

            _name.Dock = DockStyle.Top;
            _name.Font = new Font("Arial", 10, FontStyle.Bold);
            _name.Padding = new Padding(6);
            _name.Height = 48;

            _price.Dock = DockStyle.Top;
            _price.Font = new Font("Arial", 10, FontStyle.Regular);
            _price.ForeColor = Color.FromArgb(200, 0, 0);
            _price.Padding = new Padding(6, 0, 6, 6);

            _addToCart.Text = "Add to Cart";
            _addToCart.Dock = DockStyle.Bottom;
            _addToCart.Height = 36;
            _addToCart.BackColor = Color.Black;
            _addToCart.ForeColor = Color.White;
            _addToCart.FlatStyle = FlatStyle.Flat;
            _addToCart.Cursor = Cursors.Hand;
            _addToCart.Click += AddToCart_Click;

            Controls.Add(_addToCart);
            Controls.Add(_price);
            Controls.Add(_name);
            Controls.Add(_image);
        }

        public void Bind(Product product)
        {
            _product = product;
            _name.Text = product.Name;
            _price.Text = string.Format("${0:0.00}", product.Price);
            _ = LoadImageAsync(product.ImageUrl);
        }

        private async Task LoadImageAsync(string url)
        {
            try
            {
                using var http = new HttpClient();
                var data = await http.GetByteArrayAsync(url);
                using var ms = new System.IO.MemoryStream(data);
                _image.Image = Image.FromStream(ms);
            }
            catch
            {
                _image.Image = null; // leave blank if loading fails
            }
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
                var cartService = new CartService();
                cartService.AddToCart(Session.CurrentUser!.Id, _product.Id, 1);
                MessageBox.Show("Added to cart.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add to cart: {ex.Message}");
            }
        }
    }
}
