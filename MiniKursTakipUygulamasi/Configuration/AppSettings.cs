using System.Text.Json;

namespace MiniKursTakipUygulamasi.Configuration
{
    public static class AppSettings
    {
        private const string DefaultSqlConnection = "Server=(localdb)\\MSSQLLocalDB;Database=EgitimKursTakip;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        public static string DefaultConnectionString => ReadConnectionString();

        private static string ReadConnectionString()
        {
            var envConnection = Environment.GetEnvironmentVariable("EGITIM_KURS_TAKIP_CONNECTION");
            if (!string.IsNullOrWhiteSpace(envConnection))
            {
                return envConnection;
            }

            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
            {
                return DefaultSqlConnection;
            }

            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings) &&
                    connectionStrings.TryGetProperty("DefaultConnection", out var defaultConnection))
                {
                    var value = defaultConnection.GetString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        return value;
                    }
                }
            }
            catch
            {
                // Ayar dosyası bozuksa uygulama yine de varsayılan LocalDB bağlantısını dener.
            }

            return DefaultSqlConnection;
        }
    }
}
