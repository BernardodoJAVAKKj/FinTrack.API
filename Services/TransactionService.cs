using FinTrack.API.Data;
using FinTrack.API.DTOs;
using FinTrack.API.Entities;
using FinTrack.API.Enums;

namespace FinTrack.API.Services;

public class TransactionService
{
    // Contexto do banco de dados
    private readonly AppDbContext _context;

    // Injeta o AppDbContext no service
    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    // Cria uma nova transação
    public async Task<Transaction> Create(
        TransactionDto dto,
        TransactionType type)
    {
        // Cria objeto Transaction com os dados recebidos
        var transaction = new Transaction
        {
            Title = dto.Title,
            Amount = dto.Amount,
            Type = type
        };

        // Adiciona no banco
        _context.Transactions.Add(transaction);

        // Salva alterações
        await _context.SaveChangesAsync();

        // Retorna a transação criada
        return transaction;
    }

    // Retorna todas as transações
    public List<Transaction> GetAll()
    {
        return _context.Transactions.ToList();
    }

    // Busca transação pelo Id
    public Transaction? GetById(Guid id)
    {
        return _context.Transactions.FirstOrDefault(x => x.Id == id);
    }

    // Deleta uma transação pelo Id
    public async Task<bool> Delete(Guid id)
    {
        // Procura a transação no banco
        var transaction = await _context.Transactions.FindAsync(id);

        // Se não existir retorna false
        if (transaction == null)
            return false;

        // Remove do banco
        _context.Transactions.Remove(transaction);

        // Salva alterações
        await _context.SaveChangesAsync();

        // Retorna true indicando sucesso
        return true;
    }
}