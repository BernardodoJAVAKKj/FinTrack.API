namespace FinTrack.API.DTOs;

// DTO usado para receber dados da requisição
public class TransactionDto
{
    // Encapsulamento das variaveis do dto
    public string Title { get; set; } = string.Empty;

    
    public decimal Amount { get; set; }
}