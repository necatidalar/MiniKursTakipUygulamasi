using System.Text.Json;
using MiniKursTakipUygulamasi.Models;

namespace MiniKursTakipUygulamasi.DAL
{
    public class JsonKursTakipRepository : IKursTakipRepository
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public string DataFolder { get; }
        public string DataFile { get; }

        public JsonKursTakipRepository(string? dataFile = null)
        {
            DataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MiniKursTakipUygulamasi");
            DataFile = dataFile ?? Path.Combine(DataFolder, "veriler.json");
        }

        public UygulamaVerisi Load()
        {
            Directory.CreateDirectory(DataFolder);
            if (!File.Exists(DataFile)) return new UygulamaVerisi();

            var json = File.ReadAllText(DataFile);
            return JsonSerializer.Deserialize<UygulamaVerisi>(json, JsonOptions) ?? new UygulamaVerisi();
        }

        public void Save(UygulamaVerisi veri)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DataFile) ?? DataFolder);
            var json = JsonSerializer.Serialize(veri, JsonOptions);
            File.WriteAllText(DataFile, json);
        }
    }
}
