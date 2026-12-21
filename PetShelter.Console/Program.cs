using System.Text;
using PetShelter.Common.Extensions;
using PetShelter.Common.Models;
using PetShelter.Common.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine(Animal.ShelterName);

ICrudService<Animal> animals = new CrudService<Animal>();
ICrudService<Adopter> adopters = new CrudService<Adopter>();
ICrudService<AdoptionContract> contracts = new CrudService<AdoptionContract>();

PrintHeader("1. Create: додаємо тварин");
var rex = new Dog("Рекс", 3, 28.5, "вівчарка", isTrained: true, walksPerDay: 3);
var bim = new Dog("Бім", 9, 12, "такса", isTrained: false, walksPerDay: 2);
var murka = new Cat("Мурка", 2, 4.2, "триколірна", isSterilized: true, isIndoor: true);
var snizhok = new Cat("Сніжок", 0, 1.1, "біле", isSterilized: false, isIndoor: true);
animals.Create(rex);
animals.Create(bim);
animals.Create(murka);
animals.Create(snizhok);
Console.WriteLine($"Зареєстровано тварин: {Animal.GetRegisteredCount()}");

PrintHeader("2. ReadAll: усі тварини");
PrintAll(animals.ReadAll());

PrintHeader("3. Read: пошук за Id");
var found = animals.Read(murka.Id);
Console.WriteLine($"Id: {found.Id}");
Console.WriteLine($"{found.Name} каже: {found.MakeSound()}");
Console.WriteLine($"Вікова категорія: {found.GetAgeCategory()}");

PrintHeader("4. Update: Бім підріс і пройшов дресирування");
Console.WriteLine($"До:    {animals.Read(bim.Id)}");
// новий об'єкт з тим самим Id замінює старий
animals.Update(new Dog
{
    Id = bim.Id,
    Name = bim.Name,
    Age = 10,
    WeightKg = 12.6,
    Breed = bim.Breed,
    IsTrained = true,
    WalksPerDay = bim.WalksPerDay
});
Console.WriteLine($"Після: {animals.Read(bim.Id)}");

PrintHeader("5. Подія: тварину забирають додому");
var olena = new Adopter("Олена Коваль", "+380 00 000 00 00", "Полтава");
adopters.Create(olena);

var chosen = animals.Read(bim.Id);
// підписка на подію: іменований метод і лямбда-вираз
chosen.Adopted += OnAnimalAdopted;
chosen.Adopted += (animal, adopter) => contracts.Create(new AdoptionContract(animal, adopter));
chosen.Adopt(olena);
PrintAll(contracts.ReadAll());

Console.WriteLine("Ще шукають дім:");
PrintAll(animals.ReadAll().OnlyAvailable());

PrintHeader("6. Remove: видаляємо Рекса");
animals.Remove(rex);
PrintAll(animals.ReadAll());

try
{
    animals.Read(rex.Id);
}
catch (KeyNotFoundException ex)
{
    Console.WriteLine($"Очікувана помилка: {ex.Message}");
}

PrintHeader("7. Save та Load: збереження у файл");
const string filePath = "animals.json";
animals.Save(filePath);
Console.WriteLine($"Збережено у файл {filePath}");

ICrudService<Animal> restored = new CrudService<Animal>();
restored.Load(filePath);
Console.WriteLine("Завантажено в новий сервіс:");
PrintAll(restored.ReadAll());

// обробник події, сигнатура збігається з делегатом AnimalAdoptedHandler
static void OnAnimalAdopted(Animal animal, Adopter adopter) =>
    Console.WriteLine($"{animal.Name} їде додому! Новий власник: {adopter}");

static void PrintHeader(string text)
{
    Console.WriteLine();
    Console.WriteLine($"=== {text} ===");
}

static void PrintAll<T>(IEnumerable<T> items)
{
    foreach (var item in items)
        Console.WriteLine($" - {item}");
}
