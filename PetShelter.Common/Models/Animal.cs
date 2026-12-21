using System.Text.Json.Serialization;

namespace PetShelter.Common.Models;

// делегат: описує сигнатуру обробників події "тварину забрали додому"
public delegate void AnimalAdoptedHandler(Animal animal, Adopter adopter);

/// <summary>Базовий абстрактний клас для всіх тварин притулку.</summary>
// Атрибути потрібні, щоб JSON зберігав конкретний тип тварини (Dog або Cat)
[JsonDerivedType(typeof(Dog), "dog")]
[JsonDerivedType(typeof(Cat), "cat")]
public abstract class Animal : IEntity
{
    // статичне поле: спільне для всіх тварин
    private static int _registeredCount;

    // статична властивість тільки для читання
    public static string ShelterName { get; }

    // статичний конструктор: виконується один раз, перед першим використанням класу
    static Animal()
    {
        ShelterName = "Притулок \"Добрі лапи\"";
        _registeredCount = 0;
    }

    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public double WeightKg { get; set; }

    [JsonInclude]
    public bool IsAdopted { get; private set; }

    // подія: виникає, коли тварину забирають із притулку
    public event AnimalAdoptedHandler? Adopted;

    // конструктор без параметрів (потрібен для десеріалізації, лічильник не змінює)
    protected Animal() { }

    // конструктор з параметрами: реєструє нову тварину
    protected Animal(string name, int age, double weightKg)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я тварини не може бути порожнім.", nameof(name));
        if (age < 0)
            throw new ArgumentOutOfRangeException(nameof(age), "Вік не може бути від'ємним.");
        if (weightKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Вага має бути додатною.");

        Name = name;
        Age = age;
        WeightKg = weightKg;
        // атомарне збільшення: конструктор можуть одночасно викликати кілька потоків
        Interlocked.Increment(ref _registeredCount);
    }

    // статичний метод
    public static int GetRegisteredCount() => Volatile.Read(ref _registeredCount);

    // статичний метод: створює випадкову тварину (собаку або кота)
    public static Animal CreateNew() =>
        Random.Shared.Next(2) == 0 ? Dog.CreateNew() : Cat.CreateNew();

    // абстрактний метод: кожен нащадок реалізує його по-своєму
    public abstract string MakeSound();

    // метод: передає тварину новому власнику та викликає подію
    public void Adopt(Adopter adopter)
    {
        ArgumentNullException.ThrowIfNull(adopter);
        if (IsAdopted)
            throw new InvalidOperationException($"{Name} вже має власника.");

        IsAdopted = true;
        Adopted?.Invoke(this, adopter);
    }

    // перевизначений метод
    public override string ToString() =>
        $"{Name}, вік: {Age}, вага: {WeightKg} кг, {(IsAdopted ? "має власника" : "шукає дім")}";
}
