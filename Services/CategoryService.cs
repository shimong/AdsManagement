using AdsManagement.Models;
using System.Text.Json;

namespace AdsManagement.Services
{
    public class CategoryService
    {
        private readonly string _filePath = Path.Combine("Data", "categories.json");
        private readonly object _lock = new();
        private List<Category> _categories = new();

        public CategoryService()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                if (!string.IsNullOrWhiteSpace(json))
                    _categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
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
                var json = JsonSerializer.Serialize(_categories, options);
                File.WriteAllText(_filePath, json);
            }
        }

        public IEnumerable<Category> GetAll() => _categories;

        public Category? GetById(Guid id) => _categories.FirstOrDefault(c => c.Id == id);

        public bool Exists(string name) =>
            _categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        public void Add(Category category)
        {
            lock (_lock)
            {
                _categories.Add(category);
                SaveChanges();
            }
        }

        public void Update(Category category)
        {
            lock (_lock)
            {
                var existing = GetById(category.Id);
                if (existing == null) return;

                _categories[_categories.IndexOf(existing)] = category;
                SaveChanges();
            }
        }

        public void Delete(Guid id)
        {
            lock (_lock)
            {
                var category = GetById(id);
                if (category == null) return;

                _categories.Remove(category);
                SaveChanges();
            }
        }
    }
}
