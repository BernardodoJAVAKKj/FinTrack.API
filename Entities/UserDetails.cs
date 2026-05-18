namespace FinTrack.API.Entities;

// Entidade dados do usuário
public class UserDetails
{
    //encapsulamento das variaveis 
    
    // id do Usuario (primary Key)
    public Guid Id { get; set; }

    // Nome do usuário
    public string Name { get; set; } = string.Empty;

    // Email do usuário
    public string Email { get; set; } = string.Empty;

    // Senha do usuário
    public string Password { get; set; } = string.Empty;

    // Data de criacao da conta
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}