namespace PetShelter.Common.Models;

/// <summary>Собака. Наслідується від Animal.</summary>
public class Dog : Animal
{
    // статичні поля: дані для генерації
    private static readonly string[] Names = { "Рекс", "Бім", "Арчі", "Джек", "Сірко", "Луна" };
    private static readonly string[] Breeds = { "вівчарка", "такса", "лабрадор", "хаскі", "дворняга" };

    public string Breed { get; set; } = string.Empty;
    public bool IsTrained { get; set; }
    public int WalksPerDay { get; set; }

    // конструктор без параметрів
    public Dog() { }

    // конструктор, що викликає конструктор базового класу
    public Dog(string name, int age, double weightKg, string breed, bool isTrained, int walksPerDay)
        : base(name, age, weightKg)
    {
        Breed = breed;
        IsTrained = isTrained;
        WalksPerDay = walksPerDay;
    }

    // статичний метод: створює собаку зі згенерованими даними
    // Random.Shared можна безпечно викликати з кількох потоків
    public static new Dog CreateNew() => new(
        name: Names[Random.Shared.Next(Names.Length)],
        age: Random.Shared.Next(0, 16),
        weightKg: Math.Round(3 + Random.Shared.NextDouble() * 47, 1),
        breed: Breeds[Random.Shared.Next(Breeds.Length)],
        isTrained: Random.Shared.Next(2) == 0,
        walksPerDay: Random.Shared.Next(1, 5));

    // метод: реалізація абстрактного методу
    public override string MakeSound() => "Гав!";

    public override string ToString() =>
        $"Собака {base.ToString()}, порода: {Breed}, " +
        $"{(IsTrained ? "дресирований" : "недресирований")}, прогулянок на день: {WalksPerDay}";
}
