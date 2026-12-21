using System.Collections;
using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using PetShelter.Common.Models;

namespace PetShelter.Common.Services;

/// <summary>
/// Потокобезпечний CRUD сервіс. Дані лежать у ConcurrentDictionary,
/// а SaveAsync зберігає їх у JSON файл за шляхом FilePath.
/// </summary>
public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // щоб кирилиця у файлі була читабельною
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // потокобезпечна колекція: окремий lock для кожної операції не потрібен
    private readonly ConcurrentDictionary<Guid, T> _items = new();

    // пропускає до файлу лише один потік; на відміну від lock, дозволяє await усередині
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public string FilePath { get; }

    public CrudServiceAsync(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = filePath;
    }

    // Операції з пам'яттю миттєві, тому повертаємо вже завершений Task

    /// <returns>false, якщо елемент з таким Id вже існує.</returns>
    public Task<bool> CreateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Task.FromResult(_items.TryAdd(element.Id, element));
    }

    public Task<T> ReadAsync(Guid id) =>
        _items.TryGetValue(id, out var element)
            ? Task.FromResult(element)
            : Task.FromException<T>(new KeyNotFoundException($"Елемент з Id {id} не знайдено."));

    public Task<IEnumerable<T>> ReadAllAsync() =>
        Task.FromResult<IEnumerable<T>>(_items.Values);

    /// <summary>Пагінація: повертає сторінку page (нумерація з 1) по amount елементів.</summary>
    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(amount, 1);

        // словник не гарантує порядку, тому сортуємо за Id, щоб сторінки не перетинались
        IEnumerable<T> result = _items.Values
            .OrderBy(x => x.Id)
            .Skip((page - 1) * amount)
            .Take(amount)
            .ToList();
        return Task.FromResult(result);
    }

    /// <returns>false, якщо елемента з таким Id немає.</returns>
    public Task<bool> UpdateAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);

        // TryUpdate замінює значення, лише якщо його не встиг змінити інший потік;
        // якщо встиг, читаємо нове значення і пробуємо ще раз
        while (_items.TryGetValue(element.Id, out var current))
        {
            if (_items.TryUpdate(element.Id, element, current))
                return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    /// <returns>false, якщо елемента з таким Id немає.</returns>
    public Task<bool> RemoveAsync(T element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return Task.FromResult(_items.TryRemove(element.Id, out _));
    }

    /// <returns>false, якщо файл не вдалося записати.</returns>
    public async Task<bool> SaveAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            // using закриває файл навіть у разі помилки
            await using var stream = File.Create(FilePath);
            await JsonSerializer.SerializeAsync(stream, _items.Values, JsonOptions);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    /// <summary>Завантажує дані з файлу FilePath, замінюючи поточні.</summary>
    public async Task LoadAsync()
    {
        await _fileLock.WaitAsync();
        try
        {
            await using var stream = File.OpenRead(FilePath);
            var loaded = await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions) ?? new List<T>();

            _items.Clear();
            foreach (var element in loaded)
                _items[element.Id] = element;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    // реалізація IEnumerable: дозволяє foreach і LINQ безпосередньо над сервісом
    public IEnumerator<T> GetEnumerator() => _items.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
