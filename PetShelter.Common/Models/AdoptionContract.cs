namespace PetShelter.Common.Models;

/// <summary>Договір про передачу тварини новому власнику.</summary>
public class AdoptionContract : IEntity
{
    // статичне поле: базовий внесок, однаковий для всіх договорів
    private static readonly decimal BaseFee = 300m;

    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AnimalId { get; set; }
    public Guid AdopterId { get; set; }
    public DateTime SignedAt { get; set; }
    public decimal Fee { get; set; }

    // конструктор без параметрів
    public AdoptionContract() { }

    // конструктор з параметрами
    public AdoptionContract(Animal animal, Adopter adopter)
    {
        AnimalId = animal.Id;
        AdopterId = adopter.Id;
        SignedAt = DateTime.Now;
        Fee = CalculateFee(animal);
    }

    // статичний метод: за літніх тварин (від 8 років) внесок удвічі менший
    public static decimal CalculateFee(Animal animal) =>
        animal.Age >= 8 ? BaseFee / 2 : BaseFee;

    // статичний метод: створює договір для згенерованих тварини та власника
    public static AdoptionContract CreateNew() => new(Animal.CreateNew(), Adopter.CreateNew());

    public override string ToString() =>
        $"Договір від {SignedAt:dd.MM.yyyy}, внесок: {Fee} грн";
}
