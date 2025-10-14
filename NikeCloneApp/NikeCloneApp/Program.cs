using System;
using System.Windows.Forms;
using NikeCloneApp.Data;

namespace NikeCloneApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Ensure DB exists and is seeded with sample data
                DbInitializer.EnsureSeeded();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Application.Run(new NikeCloneApp.Forms.HomeForm());
        }
    }

    internal static class ApplicationConfiguration
    {
        public static void Initialize()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }
    }
}
