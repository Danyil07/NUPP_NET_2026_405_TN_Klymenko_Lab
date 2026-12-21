namespace PetShelter.Common.Models;

/// <summary>Кіт. Наслідується від Animal.</summary>
public class Cat : Animal
{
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

    // метод: реалізація абстрактного методу
    public override string MakeSound() => "Няв!";

    public override string ToString() =>
        $"Кіт {base.ToString()}, забарвлення: {FurColor}, " +
        $"стерилізація: {(IsSterilized ? "так" : "ні")}, домашній: {(IsIndoor ? "так" : "ні")}";
}
