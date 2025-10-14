using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NikeCloneApp.Services;

namespace NikeCloneApp.Forms
{
    public class RegisterForm : Form
    {
        private readonly TextBox _email = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly TextBox _confirm = new TextBox();
        private readonly Button _submit = new Button();

        public RegisterForm()
        {
            Text = "Register";
            Width = 420;
            Height = 280;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            BuildLayout();
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 6 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label { Text = "Email", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 0);
            layout.Controls.Add(_email, 1, 0);

            layout.Controls.Add(new Label { Text = "Password", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 1);
            _password.UseSystemPasswordChar = true;
            layout.Controls.Add(_password, 1, 1);

            layout.Controls.Add(new Label { Text = "Confirm Password", AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) }, 0, 2);
            _confirm.UseSystemPasswordChar = true;
            layout.Controls.Add(_confirm, 1, 2);

            _submit.Text = "Create Account";
            _submit.BackColor = Color.Black;
            _submit.ForeColor = Color.White;
            _submit.FlatStyle = FlatStyle.Flat;
            _submit.Width = 140;
            _submit.Click += Submit_Click;
            layout.Controls.Add(_submit, 1, 3);

            Controls.Add(layout);
        }

        private void Submit_Click(object? sender, EventArgs e)
        {
            var email = _email.Text?.Trim() ?? string.Empty;
            var pass = _password.Text ?? string.Empty;
            var confirm = _confirm.Text ?? string.Empty;

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email.");
                return;
            }
            if (string.IsNullOrWhiteSpace(pass) || pass.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.");
                return;
            }
            if (pass != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                var us = new UserService();
                var user = us.Register(email, pass);
                if (user == null)
                {
                    MessageBox.Show("Email already registered.");
                    return;
                }
                MessageBox.Show("Account created. You can login now.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}");
            }
        }

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
