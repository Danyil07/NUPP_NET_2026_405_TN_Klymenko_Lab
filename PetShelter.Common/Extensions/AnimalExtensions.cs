using PetShelter.Common.Models;

namespace PetShelter.Common.Extensions;

/// <summary>Методи розширення для тварин.</summary>
public static class AnimalExtensions
{
    // метод розширення: визначає вікову категорію тварини
    public static string GetAgeCategory(this Animal animal) => animal.Age switch
    {
        < 1 => "малюк",
        < 8 => "дорослий",
        _ => "літній"
    };

    // метод розширення для колекції: лише тварини без власника
    public static IEnumerable<Animal> OnlyAvailable(this IEnumerable<Animal> animals) =>
        animals.Where(a => !a.IsAdopted);
}
