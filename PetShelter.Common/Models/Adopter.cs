namespace PetShelter.Common.Models;

/// <summary>Людина, яка забирає тварину з притулку.</summary>
public class Adopter : IEntity
{
    // статичні поля: дані для генерації
    private static readonly string[] Names = { "Олена Коваль", "Іван Бондар", "Марія Шевчук", "Петро Мельник" };
    private static readonly string[] Cities = { "Полтава", "Київ", "Харків", "Львів", "Одеса" };

    public Guid Id { get; init; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    // конструктор без параметрів
    public Adopter() { }

    // конструктор з параметрами
    public Adopter(string fullName, string phone, string city)
    {
        FullName = fullName;
        Phone = phone;
        City = city;
    }

    // статичний метод: створює людину зі згенерованими даними
    public static Adopter CreateNew() => new(
        fullName: Names[Random.Shared.Next(Names.Length)],
        phone: $"+380 00 {Random.Shared.Next(0, 10_000_000):000 00 00}",
        city: Cities[Random.Shared.Next(Cities.Length)]);

    public override string ToString() => $"{FullName}, тел.: {Phone}, місто: {City}";
}
