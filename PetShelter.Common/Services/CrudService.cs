using System.Text.Encodings.Web;
using System.Text.Json;
using PetShelter.Common.Models;

namespace PetShelter.Common.Services;

/// <summary>Дженерік CRUD сервіс, що зберігає елементи у Dictionary за їхнім Id.</summary>
public class CrudService<T> : ICrudService<T> where T : class, IEntity
{
    // статичне поле: спільні налаштування серіалізації
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // щоб кирилиця у файлі була читабельною
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly Dictionary<Guid, T> _items = new();

    public void Create(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_items.TryAdd(element.Id, element))
            throw new InvalidOperationException($"Елемент з Id {element.Id} вже існує.");
    }

    public T Read(Guid id) =>
        _items.TryGetValue(id, out var element) ? element : throw NotFound(id);

    // ToList створює копію, тож сервіс можна змінювати під час перебору результату
    public IEnumerable<T> ReadAll() => _items.Values.ToList();

    public void Update(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_items.ContainsKey(element.Id))
            throw NotFound(element.Id);

        _items[element.Id] = element;
    }

    public void Remove(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (!_items.Remove(element.Id))
            throw NotFound(element.Id);
    }

    // додаткове завдання: серіалізація у JSON файл
    public void Save(string filePath)
    {
        var json = JsonSerializer.Serialize(_items.Values.ToList(), JsonOptions);
        File.WriteAllText(filePath, json);
    }

    // додаткове завдання: завантаження з JSON файлу (замінює поточні дані)
    public void Load(string filePath)
    {
        var json = File.ReadAllText(filePath);
        var loaded = JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();

        _items.Clear();
        foreach (var element in loaded)
            _items.Add(element.Id, element);
    }

    private static KeyNotFoundException NotFound(Guid id) =>
        new($"Елемент з Id {id} не знайдено.");
}
