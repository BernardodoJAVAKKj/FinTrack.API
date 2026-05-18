using FinTrack.API.Enums;

namespace FinTrack.API.Entities;

   //Entidade Transaction
public class Transaction
{
    //Encapsulamento das variaveis
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}