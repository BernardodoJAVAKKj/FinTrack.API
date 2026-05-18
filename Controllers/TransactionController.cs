using FinTrack.API.DTOs;
using FinTrack.API.Enums;
using FinTrack.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.API.Controllers;

// Define que essa classe é um controller da API
[ApiController]

// Rota base da API
[Route("api/transactions")]
public class TransactionController : ControllerBase
{
    // Service responsável pelas regras de negócio
    private readonly TransactionService _service;

    // Injeta o service no controller
    public TransactionController(TransactionService service)
    {
        _service = service;
    }

    // Cria uma nova transação
    // Exemplo:
    // POST /api/transactions/expense
    [HttpPost("{type}")]
    public async Task<IActionResult> Create(
        string type,
        [FromBody] TransactionDto dto)
    {
        // Converte string para enum
        if (!Enum.TryParse<TransactionType>(
                type,
                true,
                out var transactionType))
        {
            return BadRequest(
                "Tipo inválido. Use income ou expense.");
        }

        // Chama o service para criar a transacao
        
        var result = await _service.Create(dto, transactionType);

        // Retorna status 200 com os dados
        
        return Ok(result);
    }

    // Retorna todas as transações
    
    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _service.GetAll();

        return Ok(result);
    }

    // Busca transação pelo Id

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var result = _service.GetById(id);

        // Se não encontrar retorna 404
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // Deleta transação pelo Id
    
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.Delete(id);

        // Se não encontrar retorna 404
        if (!deleted)
            return NotFound();

        // 204 = deletado com sucesso
        return NoContent();
    }
}