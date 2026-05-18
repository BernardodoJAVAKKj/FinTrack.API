using FinTrack.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.API.Data;

 //  responsável pela conexão com o banco
public class AppDbContext : DbContext
{
    // Recebe as configurações do banco (SQLite)
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Representa a tabela Transactions no banco
    public DbSet<Transaction> Transactions => Set<Transaction>();
}