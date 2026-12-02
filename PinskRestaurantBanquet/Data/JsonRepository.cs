using System.Text.Json;
using PinskRestaurantBanquet.Models;

namespace PinskRestaurantBanquet.Data;

public class JsonRepository<T> : IRepository<T> where T : class
{
    private readonly string _filePath;
    private List<T> _items;

    public JsonRepository(string fileName)
    {
        // Формируем путь к папке с программой
        string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        // Теперь файлы хранятся в папке Data
        _filePath = Path.Combine(appDirectory, "Data", fileName);

        _items = LoadFromFile();
    }

    private List<T> LoadFromFile()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        try
        {
            string json = File.ReadAllText(_filePath);
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
        }
        catch (Exception ex)
        {
            // В реальном проекте здесь должно быть логирование
            Console.WriteLine($"Ошибка при чтении файла {_filePath}: {ex.Message}");
            return new List<T>();
        }
    }

    public void SaveToFile()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_items, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            throw new Exception($"Не удалось сохранить данные в файл: {ex.Message}");
        }
    }

    public List<T> GetAll() => _items;

    public void Add(T item)
    {
        _items.Add(item);
    }

    public void Update(T item)
    {
        // Логика обновления зависит от типа. Поскольку у нас нет базового интерфейса с Id для всех,
        // мы удаляем старый и добавляем новый, либо ищем по ссылке.
        // Для универсальности оставим просто заглушку, а обновление реализуем через свойства конкретного объекта в памяти.
        // (Так как List хранит ссылки на объекты, при изменении свойств объекта в памяти, 
        // нам достаточно потом вызвать SaveToFile()).
    }

    public void Delete(Guid id)
    {
        // Поскольку у нас разные классы, мы используем рефлексию для поиска свойства "Id"
        var prop = typeof(T).GetProperty("Id");
        if (prop != null)
        {
            var itemToRemove = _items.FirstOrDefault(x => (Guid)prop.GetValue(x)! == id);
            if (itemToRemove != null)
            {
                _items.Remove(itemToRemove);
            }
        }
    }
}