using AdsManagement.Models;
using System.Text.Json;

namespace AdsManagement.Services
{
    public class AdService
    {
        private readonly string _filePath = Path.Combine("Data", "ads.json");
        private readonly object _lock = new();
        private List<Ad> _ads = new();

        public AdService()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                if (!string.IsNullOrWhiteSpace(json))
                    _ads = JsonSerializer.Deserialize<List<Ad>>(json) ?? new List<Ad>();
            }
        }

        private void SaveChanges()
        {
            lock (_lock)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                var json = JsonSerializer.Serialize(_ads, options);
                File.WriteAllText(_filePath, json);
            }
        }

        public IEnumerable<Ad> GetAll() => _ads;

        public Ad? GetById(Guid id) => _ads.FirstOrDefault(x => x.Id == id);

        public void Add(Ad ad)
        {
            lock (_lock)
            {
                _ads.Add(ad);
                SaveChanges();
            }
        }

        public void Update(Ad ad)
        {
            lock (_lock)
            {
                var existing = GetById(ad.Id);
                if (existing is null) return;
                _ads[_ads.IndexOf(existing)] = ad;
                SaveChanges();
            }
        }

        public void Delete(Guid id)
        {
            lock (_lock)
            {
                var ad = GetById(id);
                if (ad is null) return;
                _ads.Remove(ad);
                SaveChanges();
            }
        }

        public bool ExistsCategory(string categoryName)
        {
            return _ads.Any(a => a.Category.Equals(categoryName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
