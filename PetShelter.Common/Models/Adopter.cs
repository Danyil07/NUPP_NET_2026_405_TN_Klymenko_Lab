namespace PetShelter.Common.Models;

/// <summary>Людина, яка забирає тварину з притулку.</summary>
public class Adopter : IEntity
{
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

    public override string ToString() => $"{FullName}, тел.: {Phone}, місто: {City}";
}
