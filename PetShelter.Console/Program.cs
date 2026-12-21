using System.Collections.Concurrent;
using System.Text;
using PetShelter.Common.Models;
using PetShelter.Common.Services;
using PetShelter.ConsoleApp;

const int count = 2000;
const string filePath = "animals.json";

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine(Animal.ShelterName);

var service = new CrudServiceAsync<Animal>(filePath);

PrintHeader($"1. Паралельне створення {count} тварин");
var threadIds = new ConcurrentDictionary<int, bool>();
await Parallel.ForEachAsync(Enumerable.Range(0, count), async (_, _) =>
{
    threadIds.TryAdd(Environment.CurrentManagedThreadId, true);
    await service.CreateAsync(Animal.CreateNew());
});
Console.WriteLine($"Тварин у сервісі: {service.Count()}");
Console.WriteLine($"Лічильник Animal: {Animal.GetRegisteredCount()}");
Console.WriteLine($"Задіяно потоків:  {threadIds.Count}");

PrintHeader("2. Мінімум, максимум і середнє (LINQ)");
PrintStats("Вік усіх тварин, років", service.Select(a => (double)a.Age));
PrintStats("Вага собак, кг", service.OfType<Dog>().Select(d => d.WeightKg));
PrintStats("Вага котів, кг", service.OfType<Cat>().Select(c => c.WeightKg));
PrintStats("Прогулянок собак на день", service.OfType<Dog>().Select(d => (double)d.WalksPerDay));

PrintHeader("3. Пагінація: по 3 тварини на сторінці");
for (var page = 1; page <= 2; page++)
{
    Console.WriteLine($"Сторінка {page}:");
    foreach (var animal in await service.ReadAllAsync(page, 3))
        Console.WriteLine($" - {animal}");
}

PrintHeader("4. ReadAsync, UpdateAsync, RemoveAsync");
var first = (await service.ReadAllAsync(1, 1)).Single();
var found = await service.ReadAsync(first.Id);
Console.WriteLine($"Знайдено:           {found}");

found.Age++;
Console.WriteLine($"Оновлено:           {await service.UpdateAsync(found)}, новий вік: {(await service.ReadAsync(found.Id)).Age}");
Console.WriteLine($"Видалено:           {await service.RemoveAsync(found)}");
Console.WriteLine($"Видалено повторно:  {await service.RemoveAsync(found)}");
Console.WriteLine($"Залишилося тварин:  {service.Count()}");

PrintHeader("5. SaveAsync: збереження у файл");
Console.WriteLine($"Збережено: {await service.SaveAsync()}, файл: {service.FilePath}");
var restored = new CrudServiceAsync<Animal>(filePath);
await restored.LoadAsync();
Console.WriteLine($"Завантажено назад: {restored.Count()} (собак: {restored.OfType<Dog>().Count()}, котів: {restored.OfType<Cat>().Count()})");

PrintHeader("6. Синхронізація: lock");
SyncExamples.ShowLock();

PrintHeader("7. Синхронізація: Interlocked");
SyncExamples.ShowInterlocked();

PrintHeader("8. Синхронізація: Semaphore");
SyncExamples.ShowSemaphore();

PrintHeader("9. Синхронізація: AutoResetEvent");
SyncExamples.ShowAutoResetEvent();

PrintHeader("10. Синхронізація: ManualResetEventSlim");
SyncExamples.ShowManualResetEvent();

static void PrintHeader(string text)
{
    Console.WriteLine();
    Console.WriteLine($"=== {text} ===");
}

static void PrintStats(string name, IEnumerable<double> source)
{
    var values = source.ToList();
    Console.WriteLine($"{name,-26} мін: {values.Min(),5:F1}  макс: {values.Max(),5:F1}  середнє: {values.Average(),5:F2}");
}
