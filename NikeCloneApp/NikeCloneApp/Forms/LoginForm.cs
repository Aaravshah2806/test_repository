using System;
using System.Drawing;
using System.Windows.Forms;
using NikeCloneApp.Services;
using NikeCloneApp.Utils;

namespace NikeCloneApp.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox _email = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly CheckBox _remember = new CheckBox();
        private readonly Button _login = new Button();
        private readonly Button _register = new Button();

        public LoginForm()
        {
            Text = "Login";
            Width = 420;
            Height = 280;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            BuildLayout();
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 6 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label { Text = "Email", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 0);
            layout.Controls.Add(_email, 1, 0);

            layout.Controls.Add(new Label { Text = "Password", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 1);
            _password.UseSystemPasswordChar = true;
            layout.Controls.Add(_password, 1, 1);

            _remember.Text = "Remember me";
            layout.Controls.Add(_remember, 1, 2);

            _login.Text = "Login";
            _login.BackColor = Color.Black;
            _login.ForeColor = Color.White;
            _login.FlatStyle = FlatStyle.Flat;
            _login.Width = 100;
            _login.Click += Login_Click;
            layout.Controls.Add(_login, 1, 3);

            _register.Text = "Register";
            _register.Click += Register_Click;
            layout.Controls.Add(_register, 1, 4);

            Controls.Add(layout);
        }

        private void Login_Click(object? sender, EventArgs e)
        {
            var email = _email.Text?.Trim() ?? string.Empty;
            var pass = _password.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter email and password.");
                return;
            }

            try
            {
                var us = new UserService();
                var user = us.Authenticate(email, pass);
                if (user == null)
                {
                    MessageBox.Show("Invalid credentials.");
                    return;
                }
                Session.SignIn(user);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}");
            }
        }

        private void Register_Click(object? sender, EventArgs e)
        {
            using var reg = new RegisterForm();
            reg.ShowDialog();
        }
    }
}
