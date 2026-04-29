# Reembolso Express API

Sistema de reembolso expresso de despesas corporativas diárias (transporte e alimentação).

## Tecnologias

- .NET 8 (Backend)
- ASP.NET Core Web API
- SQLite + Dapper
- React 18 + Vite + TailwindCSS (Frontend)
- xUnit + FluentAssertions + Moq (Testes)

## Pré-requisitos

- .NET 8 SDK instalado
- Visual Studio 2022+ ou VS Code

## Executando a API

### Via linha de comando

```bash
# Na raiz do projeto
dotnet run --project ReembolsoExpress.Api
```

A API estará disponível em: `http://localhost:5000`

### Via Visual Studio

1. Abrir o arquivo `ReembolsoExpress.slnx`
2. Selecionar o projeto `ReembolsoExpress.Api` como projeto de inicialização
3. Pressionar F5 ou Ctrl+F5

### Documentação (Swagger)

Em ambiente de desenvolvimento, acessa a documentação Swagger em:

`http://localhost:5000/swagger`

## Endpoint

### POST /api/despesas

Registrar uma nova despesa.

**Requisição:**

```json
{
  "nomeFuncionario": "João Silva",
  "tipo": 1,
  "valor": 50.00
}
```

**Tipos de despesa:**
- `1` = Transporte
- `2` = Alimentação

**Resposta (200 - Created):**

```json
{
  "id": 1,
  "nomeFuncionario": "João Silva",
  "tipo": 1,
  "valor": 50.00,
  "status": "APROVADO",
  "dataCriacao": "2026-04-28T20:30:00Z"
}
```

**Resposta (400 - Bad Request):**

```json
{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Erro de negócio",
  "status": 400,
  "detail": "Despesa de alimentação acima do limite permitido (R$ 100,00). Valor apresentado: R$ 150,00",
  "instance": "/api/despesas"
}
```

## Regras de Negócio

| Regra | Descrição |
|-------|------------|
| RN-01 | Tipos de despesa válidos: Transporte e Alimentação |
| RN-02 | Despesas de Alimentação acima de R$ 100,00 são recusadas automaticamente |
| RN-03 | Todas as outras despesas são aprovadas automaticamente |

## Executando os Testes

### Todos os testes

```bash
dotnet test
```

### Projeto específico

```bash
dotnet test ReembolsoExpress.Tests
```

### Com detalhes

```bash
dotnet test --verbosity detailed
```

### Cenários de Teste

| ID | Cenário | Entrada | Resultado |
|----|---------|---------|-----------|
| CT-01 | Transporte dentro do limite | Transporte, R$ 50,00 | APROVADO |
| CT-02 | Transporte acima do limite | Transporte, R$ 500,00 | APROVADO |
| CT-03 | Alimentação no limite | Alimentação, R$ 100,00 | APROVADO |
| CT-04 | Alimentação abaixo do limite | Alimentação, R$ 85,50 | APROVADO |
| CT-05 | Alimentação acima do limite | Alimentação, R$ 100,01 | RECUSADO |
| CT-06 | Alimentação significativamente acima | Alimentação, R$ 150,00 | RECUSADO |

## Estrutura do Projeto

```
ReembolsoExpress/
├── ReembolsoExpress.Api/
│   ├── Controllers/          # Endpoints da API
│   ├── Services/             # Lógica de negócio
│   ├── Repositories/         # Acesso a dados (Dapper)
│   ├── Models/
│   │   ├── Entities/         # Entidades do banco
│   │   ├── DTOs/             # Data Transfer Objects
│   │   └── Enums/            # Enumerações
│   ├── Data/                 # DbConnectionFactory
│   ├── Exceptions/           # Exceções customizadas
│   ├── Middlewares/          # Tratamento de erros
│   └── Extensions/           # Configuração de DI
└── ReembolsoExpress.Tests/
    └── Services/             # Testes unitários do Service
```

## Banco de Dados

O banco SQLite é criado automaticamente na raiz do projeto (`reembolso.db`) na primeira execução.

## Variáveis de Ambiente

A conexão com o banco está configurada no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=reembolso.db"
  }
}
```

Para alterar o caminho do banco, modifique o arquivo `ReembolsoExpress.Api/appsettings.json`.

---

## Frontend (React + Vite + TailwindCSS)

### Pré-requisitos

- Node.js 18+ instalado
- npm ou yarn

### Executando o Frontend

```bash
cd ReembolsoExpress.Web
npm install
npm run dev
```

O frontend estará disponível em: `http://localhost:5173`

### Build de Produção

```bash
npm run build
```

Os arquivos serão gerados na pasta `dist/`.

### Configuração da API

O frontend está configurado para consumir a API em `http://localhost:5000`. Para alterar, edite o arquivo `src/services/api.ts`.

## Estrutura Completa do Projeto

```
ReembolsoExpress/
├── ReembolsoExpress.Api/          # Backend .NET 8
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── Models/
│   ├── Data/
│   ├── Exceptions/
│   ├── Middlewares/
│   └── Extensions/
├── ReembolsoExpress.Tests/        # Testes unitários xUnit
│   └── Services/
├── ReembolsoExpress.Web/          # Frontend React
│   ├── src/
│   │   ├── components/            # Componentes React
│   │   ├── services/              # Serviços API (Axios)
│   │   ├── types/                 # Tipos TypeScript
│   │   ├── App.tsx
│   │   └── index.css
│   ├── tailwind.config.js
│   └── vite.config.ts
├── README.md
├── PlanoInicial.md
└── PlanoFrontend.md
```