using NUnit.Framework;
using PetShelter.Common.Models;
using PetShelter.Common.Services;

namespace PetShelter.Tests;

[TestFixture]
public class CrudServiceAsyncTests
{
    private string _filePath = null!;
    private CrudServiceAsync<Animal> _service = null!;

    // виконується перед кожним тестом: новий сервіс і унікальний файл
    [SetUp]
    public void SetUp()
    {
        _filePath = Path.Combine(Path.GetTempPath(), $"animals_{Guid.NewGuid()}.json");
        _service = new CrudServiceAsync<Animal>(_filePath);
    }

    [TearDown]
    public void TearDown() => File.Delete(_filePath);

    [Test]
    public async Task CreateAsync_NewElement_ReturnsTrueAndStoresIt()
    {
        var dog = Dog.CreateNew();

        Assert.That(await _service.CreateAsync(dog), Is.True);
        Assert.That(await _service.ReadAsync(dog.Id), Is.SameAs(dog));
    }

    [Test]
    public async Task CreateAsync_DuplicateId_ReturnsFalse()
    {
        var dog = Dog.CreateNew();
        await _service.CreateAsync(dog);

        Assert.That(await _service.CreateAsync(dog), Is.False);
        Assert.That(_service.Count(), Is.EqualTo(1));
    }

    [Test]
    public void ReadAsync_UnknownId_Throws()
    {
        Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ReadAsync(Guid.NewGuid()));
    }

    [Test]
    public async Task ReadAllAsync_ReturnsAllElements()
    {
        var animals = await AddAnimals(5);

        Assert.That(await _service.ReadAllAsync(), Is.EquivalentTo(animals));
    }

    [Test]
    public async Task ReadAllAsync_Pages_ContainEveryElementOnce()
    {
        var animals = await AddAnimals(10);

        var page1 = (await _service.ReadAllAsync(1, 4)).ToList();
        var page2 = (await _service.ReadAllAsync(2, 4)).ToList();
        var page3 = (await _service.ReadAllAsync(3, 4)).ToList();
        var page4 = (await _service.ReadAllAsync(4, 4)).ToList();

        Assert.That(new[] { page1.Count, page2.Count, page3.Count, page4.Count },
            Is.EqualTo(new[] { 4, 4, 2, 0 }));
        Assert.That(page1.Concat(page2).Concat(page3), Is.EquivalentTo(animals));
    }

    [TestCase(0, 5)]
    [TestCase(1, 0)]
    public void ReadAllAsync_InvalidPageOrAmount_Throws(int page, int amount)
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.ReadAllAsync(page, amount));
    }

    [Test]
    public async Task UpdateAsync_ExistingElement_ReplacesIt()
    {
        var cat = Cat.CreateNew();
        await _service.CreateAsync(cat);
        var changed = new Cat { Id = cat.Id, Name = "Нове ім'я", Age = 5, WeightKg = 4 };

        Assert.That(await _service.UpdateAsync(changed), Is.True);
        Assert.That((await _service.ReadAsync(cat.Id)).Name, Is.EqualTo("Нове ім'я"));
    }

    [Test]
    public async Task UpdateAsync_UnknownElement_ReturnsFalse()
    {
        Assert.That(await _service.UpdateAsync(Cat.CreateNew()), Is.False);
        Assert.That(_service, Is.Empty);
    }

    [Test]
    public async Task RemoveAsync_RemovesElementOnlyOnce()
    {
        var dog = Dog.CreateNew();
        await _service.CreateAsync(dog);

        Assert.That(await _service.RemoveAsync(dog), Is.True);
        Assert.That(await _service.RemoveAsync(dog), Is.False);
        Assert.That(_service, Is.Empty);
    }

    [Test]
    public async Task CreateAsync_FromManyThreads_LosesNothing()
    {
        const int count = 5000;

        await Parallel.ForEachAsync(Enumerable.Range(0, count),
            async (_, _) => await _service.CreateAsync(Animal.CreateNew()));

        Assert.That(_service.Count(), Is.EqualTo(count));
    }

    [Test]
    public async Task SaveAsync_ThenLoadAsync_RestoresElementsAndTypes()
    {
        var dog = Dog.CreateNew();
        var cat = Cat.CreateNew();
        await _service.CreateAsync(dog);
        await _service.CreateAsync(cat);

        Assert.That(await _service.SaveAsync(), Is.True);
        var restored = new CrudServiceAsync<Animal>(_filePath);
        await restored.LoadAsync();

        Assert.That(restored.Count(), Is.EqualTo(2));
        Assert.That((await restored.ReadAsync(dog.Id)).ToString(), Is.EqualTo(dog.ToString()));
        Assert.That(await restored.ReadAsync(cat.Id), Is.TypeOf<Cat>());
    }

    [Test]
    public async Task SaveAsync_FromManyThreads_KeepsFileValid()
    {
        await AddAnimals(200);

        var results = await Task.WhenAll(
            Enumerable.Range(0, 20).Select(_ => Task.Run(() => _service.SaveAsync())));
        var restored = new CrudServiceAsync<Animal>(_filePath);
        await restored.LoadAsync();

        Assert.That(results, Is.All.True);
        Assert.That(restored.Count(), Is.EqualTo(200));
    }

    [Test]
    public async Task SaveAsync_UnavailablePath_ReturnsFalse()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "animals.json");
        var service = new CrudServiceAsync<Animal>(path);

        Assert.That(await service.SaveAsync(), Is.False);
    }

    private async Task<List<Animal>> AddAnimals(int count)
    {
        var animals = Enumerable.Range(0, count).Select(_ => Animal.CreateNew()).ToList();
        foreach (var animal in animals)
            await _service.CreateAsync(animal);
        return animals;
    }
}
