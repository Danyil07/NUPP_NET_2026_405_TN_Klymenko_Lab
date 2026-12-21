namespace PetShelter.Common.Models;

/// <summary>Кіт. Наслідується від Animal.</summary>
public class Cat : Animal
{
    // статичні поля: дані для генерації
    private static readonly string[] Names = { "Мурка", "Сніжок", "Том", "Кузя", "Марсик", "Соня" };
    private static readonly string[] Colors = { "чорне", "біле", "руде", "сіре", "триколірне" };

    public string FurColor { get; set; } = string.Empty;
    public bool IsSterilized { get; set; }
    public bool IsIndoor { get; set; }

    // конструктор без параметрів
    public Cat() { }

    // конструктор, що викликає конструктор базового класу
    public Cat(string name, int age, double weightKg, string furColor, bool isSterilized, bool isIndoor)
        : base(name, age, weightKg)
    {
        FurColor = furColor;
        IsSterilized = isSterilized;
        IsIndoor = isIndoor;
    }

    // статичний метод: створює кота зі згенерованими даними
    public static new Cat CreateNew() => new(
        name: Names[Random.Shared.Next(Names.Length)],
        age: Random.Shared.Next(0, 19),
        weightKg: Math.Round(1 + Random.Shared.NextDouble() * 8, 1),
        furColor: Colors[Random.Shared.Next(Colors.Length)],
        isSterilized: Random.Shared.Next(2) == 0,
        isIndoor: Random.Shared.Next(2) == 0);

    // метод: реалізація абстрактного методу
    public override string MakeSound() => "Няв!";

    public override string ToString() =>
        $"Кіт {base.ToString()}, забарвлення: {FurColor}, " +
        $"стерилізація: {(IsSterilized ? "так" : "ні")}, домашній: {(IsIndoor ? "так" : "ні")}";
}
