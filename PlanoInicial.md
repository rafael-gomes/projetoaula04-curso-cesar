# Plano: API Reembolso Express (.NET 8) — v2

## Escopo do Sistema

| User Story | Funcionalidade |
|------------|----------------|
| US 01 | Registro de despesa de transporte |
| US 02 | Registro de despesa de alimentação (≤ R$ 100) |
| US 03 | Recusa automática de alimentação > R$ 100 |
| US 04 | Validação de dados obrigatórios |
| US 05 | Feedback claro do resultado |

## Estrutura da Solution

```
ReembolsoExpress/
├── ReembolsoExpress.Api/           ← Web API
└── ReembrosoExpress.Tests/         ← Testes unitários (xUnit)
```

## Estrutura do Projeto API

```
ReembolsoExpress.Api/
├── Controllers/DespesasController.cs
├── Services/
│   ├── Interfaces/IDespesaService.cs
│   └── DespesaService.cs
├── Repositories/
│   ├── Interfaces/IDespesaRepository.cs
│   └── DespesaRepository.cs
├── Models/
│   ├── Entities/Despesa.cs
│   ├── DTOs/DespesaRequestDto.cs, DespesaResponseDto.cs
│   └── Enums/TipoDespesa.cs
├── Exceptions/DomainException.cs
├── Middlewares/ExceptionHandlingMiddleware.cs
├── Data/DbConnectionFactory.cs     ← SQLite
├── Extensions/ServiceCollectionExtensions.cs
├── appsettings.json
└── Program.cs
```

## Packages

| Projeto | Pacote | Versão |
|---------|--------|--------|
| API | `Microsoft.Data.Sqlite` | 8.0.11 |
| API | `Dapper` | 2.1.35 |
| API | `Swashbuckle.AspNetCore` | 6.9.0 |
| API | `Microsoft.AspNetCore.OpenApi` | 8.0.11 |
| Testes | `xunit` | (padrão) |
| Testes | `FluentAssertions` | 6.12.2 |
| Testes | `Moq` | 4.20.72 |

## Regras de Negócio

```
RN-01: Tipos de despesa válidos = ["Transporte", "Alimentação"]
RN-02: Se Tipo == "Alimentação" E Valor > 100 → RECUSADO
RN-03: Demais casos → APROVADO
```

## Cenários de Teste (6 casos)

| ID | Cenário | Entrada | Resultado |
|----|---------|---------|-----------|
| CT-01 | Transporte dentro do limite | Transporte, R$ 50,00 | APROVADO |
| CT-02 | Transporte acima do limite | Transporte, R$ 500,00 | APROVADO |
| CT-03 | Alimentação no limite | Alimentação, R$ 100,00 | APROVADO |
| CT-04 | Alimentação abaixo do limite | Alimentação, R$ 85,50 | APROVADO |
| CT-05 | Alimentação acima do limite | Alimentação, R$ 100,01 | RECUSADO |
| CT-06 | Alimentação significativamente acima | Alimentação, R$ 150,00 | RECUSADO |

## Stack Técnica

- .NET 8
- SQLite + Dapper
- Swagger para documentação (em Development)
- ProblemDetails para erros (RFC 7807)

## Componentes Principais

| Camada | Componente | Responsabilidade |
|--------|------------|-----------------|
| **Controller** | `DespesasController` | Recebe requisições POST `/api/despesas`, valida entrada, retorna resposta |
| **Service** | `IDespesaService` / `DespesaService` | Aplicar regras de negócio (RN-02 e RN-03), definir status aprovado/recusado |
| **Repository** | `IDespesaRepository` / `DespesaRepository` | Persistir despesa no banco usando Dapper |
| **DTOs** | Request/Response | Transferência de dados entre camadas |

## Conexão SQLite

```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=reembolso.db"
  }
}
```

```csharp
// Data/DbConnectionFactory.cs
public class DbConnectionFactory
{
    private readonly string _connectionString;
    public DbConnectionFactory(IConfiguration config)
        => _connectionString = config.GetConnectionString("DefaultConnection");
    
    public SqliteConnection Criar() => new(_connectionString);
}
```

## Mapeamento User Stories ↔ Regras de Negócio

| User Story | Regra de Negócio | Critério de Aceitação |
|-----------|------------------|---------------------|
| US 01 | RN-03 | CA-03, CA-05 |
| US 02 | RN-03 | CA-04, CA-05 |
| US 03 | RN-02 | CA-02, CA-05 |
| US 04 | - | CA-06 |
| US 05 | - | CA-05 |

## Mapeamento User Stories ↔ Cenários de Teste

| User Story | Cenário de Teste |
|-----------|-----------------|
| US 01 | CT-01, CT-02 |
| US 02 | CT-03, CT-04 |
| US 03 | CT-05, CT-06 |

## Próximos Passos para Implementação

1. ✅ Criar projeto Web API .NET 8
2. ✅ Adicionar pacotes: Dapper, Microsoft.Data.Sqlite, Swashbuckle
3. ✅ Implementar estrutura de pastas conforme skill dotnet-api
4. ✅ Criar entidades, DTOs, enums
5. ✅ Implementar Service com regras de negócio
6. ✅ Implementar Repository com Dapper
7. ✅ Criar Controller
8. ✅ Configurar Middleware de exceções
9. ✅ Configurar Program.cs
10. ✅ Criar projeto de testes xUnit
11. ✅ Escrever testes unitários (6 cenários) - Todos passando