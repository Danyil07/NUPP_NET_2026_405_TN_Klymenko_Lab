namespace PetShelter.Common.Models;

/// <summary>Собака. Наслідується від Animal.</summary>
public class Dog : Animal
{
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

    // метод: реалізація абстрактного методу
    public override string MakeSound() => "Гав!";

    public override string ToString() =>
        $"Собака {base.ToString()}, порода: {Breed}, " +
        $"{(IsTrained ? "дресирований" : "недресирований")}, прогулянок на день: {WalksPerDay}";
}
