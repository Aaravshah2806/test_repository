using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NikeCloneApp.Models;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Forms
{
    public class AdminForm : Form
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _add = new Button();
        private readonly Button _edit = new Button();
        private readonly Button _delete = new Button();

        private readonly ProductService _productService = new ProductService();

        public AdminForm()
        {
            Text = "Admin - Products";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            if (!Session.IsAdmin)
            {
                MessageBox.Show("Admin only");
                Close();
                return;
            }

            BuildLayout();
            LoadProducts();
        }

        private void BuildLayout()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.AutoGenerateColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = "Id", Width = 50 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", Width = 220 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "Price", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CategoryId", DataPropertyName = "CategoryId", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ImageUrl", DataPropertyName = "ImageUrl", Width = 240 });

            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            _add.Text = "Add"; _add.Click += Add_Click;
            _edit.Text = "Edit"; _edit.Click += Edit_Click;
            _delete.Text = "Delete"; _delete.Click += Delete_Click;
            bottom.Controls.AddRange(new Control[] { _delete, _edit, _add });

            Controls.Add(_grid);
            Controls.Add(bottom);
        }

        private void LoadProducts()
        {
            _grid.DataSource = _productService.GetAllProducts().Select(p => new Product
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                ImageUrl = p.ImageUrl,
                Description = p.Description,
                SizeOptionsCsv = p.SizeOptionsCsv,
                ColorOptionsCsv = p.ColorOptionsCsv
            }).ToList();
        }

        private void Add_Click(object? sender, EventArgs e)
        {
            var editor = new ProductEditor();
            if (editor.ShowDialog() == DialogResult.OK)
            {
                _productService.AddOrUpdateProduct(editor.Product);
                LoadProducts();
            }
        }

        private void Edit_Click(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is Product p)
            {
                var editor = new ProductEditor(p);
                if (editor.ShowDialog() == DialogResult.OK)
                {
                    _productService.AddOrUpdateProduct(editor.Product);
                    LoadProducts();
                }
            }
        }

        private void Delete_Click(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is Product p)
            {
                if (MessageBox.Show("Delete selected product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _productService.DeleteProduct(p.Id);
                    LoadProducts();
                }
            }
        }

        private class ProductEditor : Form
        {
            public Product Product { get; private set; }

            private readonly TextBox _name = new TextBox();
            private readonly NumericUpDown _price = new NumericUpDown();
            private readonly TextBox _categoryId = new TextBox();
            private readonly TextBox _imageUrl = new TextBox();
            private readonly TextBox _description = new TextBox();
            private readonly TextBox _sizes = new TextBox();
            private readonly TextBox _colors = new TextBox();
            private readonly Button _save = new Button();

            public ProductEditor(Product? product = null)
            {
                Text = product == null ? "Add Product" : "Edit Product";
                Width = 520;
                Height = 520;
                StartPosition = FormStartPosition.CenterParent;

                Product = product != null ? new Product
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    CategoryId = product.CategoryId,
                    ImageUrl = product.ImageUrl,
                    Description = product.Description,
                    SizeOptionsCsv = product.SizeOptionsCsv,
                    ColorOptionsCsv = product.ColorOptionsCsv
                } : new Product();

                BuildLayout();
                Bind();
            }

            private void BuildLayout()
            {
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 10 };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                _price.Maximum = 10_000; _price.DecimalPlaces = 2;
                _description.Multiline = true; _description.Height = 100;

                layout.Controls.Add(new Label { Text = "Name", AutoSize = true }, 0, 0);
                layout.Controls.Add(_name, 1, 0);
                layout.Controls.Add(new Label { Text = "Price", AutoSize = true }, 0, 1);
                layout.Controls.Add(_price, 1, 1);
                layout.Controls.Add(new Label { Text = "Category Id", AutoSize = true }, 0, 2);
                layout.Controls.Add(_categoryId, 1, 2);
                layout.Controls.Add(new Label { Text = "Image URL", AutoSize = true }, 0, 3);
                layout.Controls.Add(_imageUrl, 1, 3);
                layout.Controls.Add(new Label { Text = "Description", AutoSize = true }, 0, 4);
                layout.Controls.Add(_description, 1, 4);
                layout.Controls.Add(new Label { Text = "Sizes (CSV)", AutoSize = true }, 0, 5);
                layout.Controls.Add(_sizes, 1, 5);
                layout.Controls.Add(new Label { Text = "Colors (CSV)", AutoSize = true }, 0, 6);
                layout.Controls.Add(_colors, 1, 6);

                _save.Text = "Save";
                _save.Click += (s, e) =>
                {
                    if (!int.TryParse(_categoryId.Text, out var catId))
                    {
                        MessageBox.Show("Category Id must be a number");
                        return;
                    }
                    Product.Name = _name.Text;
                    Product.Price = _price.Value;
                    Product.CategoryId = catId;
                    Product.ImageUrl = _imageUrl.Text;
                    Product.Description = _description.Text;
                    Product.SizeOptionsCsv = _sizes.Text;
                    Product.ColorOptionsCsv = _colors.Text;
                    DialogResult = DialogResult.OK;
                    Close();
                };
                layout.Controls.Add(_save, 1, 8);

                Controls.Add(layout);
            }

            private void Bind()
            {
                _name.Text = Product.Name;
                _price.Value = Product.Price;
                _categoryId.Text = Product.CategoryId == 0 ? string.Empty : Product.CategoryId.ToString();
                _imageUrl.Text = Product.ImageUrl;
                _description.Text = Product.Description;
                _sizes.Text = Product.SizeOptionsCsv;
                _colors.Text = Product.ColorOptionsCsv;
            }
        }
    }
}
