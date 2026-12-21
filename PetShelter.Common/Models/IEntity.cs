namespace PetShelter.Common.Models;

/// <summary>Сутність з унікальним ідентифікатором, яку може зберігати CRUD сервіс.</summary>
public interface IEntity
{
    Guid Id { get; }
}
