FinTrack API

API REST desenvolvida em ASP.NET Core para gerenciamento de transações financeiras.

Funcionalidades
Criar transações
Listar transações
Buscar transação por ID
Deletar transações
Separação entre receitas e despesas
Integração com SQLite
Swagger para documentação e testes
Tecnologias utilizadas
ASP.NET Core 8
Entity Framework Core
SQLite
Swagger / Swashbuckle
C#
Estrutura do projeto
FinTrack.API
│
├── Controllers
├── Data
├── DTOs
├── Entities
├── Enums
├── Services
├── Migrations
└── Program.cs
Endpoints
Criar transação
Expense
POST /api/transactions/expense
Income
POST /api/transactions/income
Body JSON
{
  "title": "Mercado",
  "amount": 150
}
Listar transações
GET /api/transactions
Buscar por ID
GET /api/transactions/{id}
Deletar transação
DELETE /api/transactions/{id}
Como executar o projeto
Clonar repositório
git clone https://github.com/BernardodoJAVAKKj/FinTrack.API.git
Entrar na pasta
cd FinTrack.API
Restaurar dependências
dotnet restore
Executar migrations
dotnet ef database update
Rodar aplicação
dotnet run
Swagger

Após iniciar o projeto:

http://localhost:5054/swagger
