using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NikeCloneApp.Controls;
using NikeCloneApp.Models;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Forms
{
    public class HomeForm : Form
    {
        private readonly MenuStrip _menu = new MenuStrip();
        private readonly ToolStripMenuItem _homeItem = new ToolStripMenuItem("Home");
        private readonly ToolStripMenuItem _menItem = new ToolStripMenuItem("Men");
        private readonly ToolStripMenuItem _womenItem = new ToolStripMenuItem("Women");
        private readonly ToolStripMenuItem _kidsItem = new ToolStripMenuItem("Kids");
        private readonly ToolStripMenuItem _searchItem = new ToolStripMenuItem("Search");
        private readonly ToolStripMenuItem _cartItem = new ToolStripMenuItem("Cart");
        private readonly ToolStripMenuItem _loginItem = new ToolStripMenuItem("Login/Register");
        private readonly ToolStripMenuItem _profileItem = new ToolStripMenuItem("Profile");
        private readonly ToolStripMenuItem _adminItem = new ToolStripMenuItem("Admin");

        private readonly Panel _heroPanel = new Panel();
        private readonly PictureBox _heroImage = new PictureBox();
        private readonly Label _heroText = new Label();

        private readonly Panel _searchPanel = new Panel();
        private readonly TextBox _searchBox = new TextBox();
        private readonly Button _searchButton = new Button();

        private readonly FlowLayoutPanel _grid = new FlowLayoutPanel();

        private readonly ProductService _productService = new ProductService();

        public HomeForm()
        {
            Text = "Nike Clone";
            Width = 1100;
            Height = 800;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;

            BuildMenu();
            BuildHero();
            BuildSearch();
            BuildGrid();

            LoadProducts();
        }

        private void BuildMenu()
        {
            _menu.BackColor = Color.White;
            _menu.RenderMode = ToolStripRenderMode.System;
            _menu.Font = new Font("Arial", 10, FontStyle.Bold);
            _menu.Items.AddRange(new ToolStripItem[] { _homeItem, _menItem, _womenItem, _kidsItem, _searchItem, _cartItem, _loginItem, _profileItem, _adminItem });
            Controls.Add(_menu);

            _homeItem.Click += (s, e) => LoadProducts();
            _menItem.Click += (s, e) => FilterByCategory("Men");
            _womenItem.Click += (s, e) => FilterByCategory("Women");
            _kidsItem.Click += (s, e) => FilterByCategory("Kids");
            _searchItem.Click += (s, e) => { _searchBox.Focus(); if (!string.IsNullOrWhiteSpace(_searchBox.Text)) DoSearch(); };
            _cartItem.Click += (s, e) => new CartForm().ShowDialog();
            _loginItem.Click += LoginItem_Click;
            _profileItem.Click += (s, e) => MessageBox.Show(Session.IsAuthenticated ? $"Logged in as: {Session.CurrentUser!.Email}" : "Not logged in");
            _adminItem.Click += (s, e) => { if (Session.IsAdmin) new AdminForm().ShowDialog(); else MessageBox.Show("Admin only"); };
            UpdateAuthMenuVisibility();
        }

        private void UpdateAuthMenuVisibility()
        {
            _profileItem.Visible = Session.IsAuthenticated;
            _adminItem.Visible = Session.IsAdmin;
            _loginItem.Visible = !Session.IsAuthenticated;
        }

        private void LoginItem_Click(object? sender, EventArgs e)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                UpdateAuthMenuVisibility();
            }
        }

        private void BuildHero()
        {
            _heroPanel.Dock = DockStyle.Top;
            _heroPanel.Height = 260;
            _heroPanel.BackColor = Color.Black;

            _heroImage.Dock = DockStyle.Fill;
            _heroImage.SizeMode = PictureBoxSizeMode.Zoom;
            _heroImage.ImageLocation = "https://via.placeholder.com/1200x260/000000/FFFFFF?text=Just+Do+It";

            _heroText.Text = "JUST DO IT";
            _heroText.ForeColor = Color.White;
            _heroText.Font = new Font("Arial", 28, FontStyle.Bold);
            _heroText.AutoSize = true;
            _heroText.BackColor = Color.FromArgb(120, 0, 0, 0);
            _heroText.Parent = _heroImage;
            _heroText.Location = new Point(30, 30);

            _heroPanel.Controls.Add(_heroImage);
            _heroPanel.Controls.Add(_heroText);
            Controls.Add(_heroPanel);
        }

        private void BuildSearch()
        {
            _searchPanel.Dock = DockStyle.Top;
            _searchPanel.Height = 50;
            _searchPanel.Padding = new Padding(16);
            _searchPanel.BackColor = Color.White;

            _searchBox.Dock = DockStyle.Fill;
            _searchBox.PlaceholderText = "Search shoes, apparel, etc...";

            _searchButton.Text = "Search";
            _searchButton.Dock = DockStyle.Right;
            _searchButton.Width = 120;
            _searchButton.BackColor = Color.Black;
            _searchButton.ForeColor = Color.White;
            _searchButton.FlatStyle = FlatStyle.Flat;
            _searchButton.Click += (s, e) => DoSearch();

            _searchPanel.Controls.Add(_searchBox);
            _searchPanel.Controls.Add(_searchButton);
            Controls.Add(_searchPanel);
        }

        private void BuildGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.AutoScroll = true;
            _grid.Padding = new Padding(16);
            _grid.WrapContents = true;
            _grid.BackColor = Color.White;
            Controls.Add(_grid);
        }

        private void LoadProducts()
        {
            var products = _productService.GetAllProducts().Take(12).ToList();
            BindGrid(products);
        }

        private void FilterByCategory(string keyword)
        {
            var products = _productService.GetAllProducts().Where(p => p.Category != null && p.Category.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            BindGrid(products);
        }

        private void DoSearch()
        {
            var q = _searchBox.Text ?? string.Empty;
            var products = string.IsNullOrWhiteSpace(q) ? _productService.GetAllProducts() : _productService.SearchProducts(q);
            BindGrid(products);
        }

        private void BindGrid(System.Collections.Generic.List<Product> products)
        {
            _grid.SuspendLayout();
            _grid.Controls.Clear();
            foreach (var p in products)
            {
                var card = new ProductCard();
                card.Bind(p);
                card.ProductClicked += Card_ProductClicked;
                _grid.Controls.Add(card);
            }
            _grid.ResumeLayout();
        }

        private void Card_ProductClicked(object? sender, Product e)
        {
            using var form = new ProductForm(e.Id);
            form.ShowDialog();
        }
    }
}
