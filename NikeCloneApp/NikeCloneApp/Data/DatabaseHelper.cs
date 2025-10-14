using System;
using System.Configuration;

namespace NikeCloneApp.Data
{
    public static class DatabaseHelper
    {
        public static string GetConnectionString()
        {
            try
            {
                var cs = ConfigurationManager.ConnectionStrings["NikeDb"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(cs))
                {
                    return cs;
                }
            }
            catch
            {
                // ignore and fallback
            }
            return "Data Source=NikeDB.db"; // fallback
        }

        public static string ConnectionString => GetConnectionString();
    }
}
