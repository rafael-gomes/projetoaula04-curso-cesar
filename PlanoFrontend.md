# Plano: Frontend React + Vite + TailwindCSS

## Objetivo

Criar um frontend simples para consumir a API Reembolso Express, permitindo o cadastro de despesas corporativas (transporte e alimentação).

## Estrutura do Projeto

```
ReembolsoExpress/
├── ReembolsoExpress.Api/         ← Backend (existente)
├── ReembolsoExpress.Tests/       ← Testes (existente)
└── ReembolsoExpress.Web/         ← NOVO: Frontend React
```

## Stack Técnica

| Tecnologia | Versão |
|------------|--------|
| React | 18.x |
| Vite | 5.x |
| TailwindCSS | 3.x |
| TypeScript | 5.x |
| Axios | 1.x (para chamadas HTTP) |

## Pacotes Recomendados

```bash
npm create vite@latest ReembolsoExpress.Web -- --template react-ts
cd ReembolsoExpress.Web
npm install -D tailwindcss postcss autoprefixer
npx tailwindcss init -p
npm install axios
```

## Estrutura de Pastas do Frontend

```
ReembolsoExpress.Web/
├── src/
│   ├── components/
│   │   ├── DespesaForm.tsx       # Formulário de cadastro
│   │   ├── ResultadoCard.tsx     # Card de resultado (aprovado/recusado)
│   │   └── Alert.tsx             # Componente de alerta
│   ├── services/
│   │   └── api.ts                # Configuração do Axios
│   ├── types/
│   │   └── index.ts              # Tipos TypeScript
│   ├── App.tsx
│   ├── index.css                 # Com Tailwind
│   └── main.tsx
├── index.html
├── package.json
├── tailwind.config.js
├── tsconfig.json
└── vite.config.ts
```

## Tipos TypeScript

```typescript
// src/types/index.ts
export enum TipoDespesa {
  Transporte = 1,
  Alimentacao = 2
}

export interface DespesaRequest {
  nomeFuncionario: string;
  tipo: TipoDespesa;
  valor: number;
}

export interface DespesaResponse {
  id: number;
  nomeFuncionario: string;
  tipo: TipoDespesa;
  valor: number;
  status: 'APROVADO' | 'RECUSADO';
  dataCriacao: string;
}
```

## Componentes

### 1. DespesaForm
- Campos: Nome do funcionário (text), Tipo (select), Valor (number)
- Validação de campos obrigatórios
- Estado de loading durante envio

### 2. ResultadoCard
- Exibe resultado: APROVADO (verde) ou RECUSADO (vermelho)
- Mostra detalhes da despesa registrada

### 3. Alert
- Mensagens de erro da API (ex: alimentação > R$ 100)

## Integração com API

```typescript
// src/services/api.ts
import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
});

export const cadastrarDespesa = async (data: DespesaRequest) => {
  const response = await api.post('/despesas', data);
  return response.data;
};
```

## Interface do Usuário

```
┌─────────────────────────────────────────┐
│  Reembolso Express                      │
├─────────────────────────────────────────┤
│                                         │
│  ┌─────────────────────────────────┐    │
│  │ Nome do Funcionário             │    │
│  └─────────────────────────────────┘    │
│                                         │
│  ┌─────────────────────────────────┐    │
│  │ Tipo de Despesa                 │    │
│  │ [Transporte / Alimentação    ] │    │
│  └─────────────────────────────────┘    │
│                                         │
│  ┌─────────────────────────────────┐    │
│  │ Valor (R$)                      │    │
│  └─────────────────────────────────┘    │
│                                         │
│  [     Registrar Despesa        ]      │
│                                         │
│  ┌─────────────────────────────────┐    │
│  │ ✅ APROVADO                     │    │
│  │ João Silva - R$ 50,00           │    │
│  └─────────────────────────────────┘    │
│                                         │
└─────────────────────────────────────────┘
```

## Fluxo de Funcionamento

1. Usuário preenche o formulário (nome, tipo, valor)
2. Usuário clica em "Registrar Despesa"
3. Frontend envia POST para `http://localhost:5000/api/despesas`
4. API processa e retorna:
   - **201 Created**: Despesa aprovada → exibe card verde
   - **400 Bad Request**: Despesa recusada (alimentação > R$ 100) → exibe erro
5. Usuário pode fazer novo cadastro

## Regras de Negócio (Frontend)

| Cenário | Ação |
|---------|------|
| Transporte qualquer valor | Envia para API → APROVADO |
| Alimentação ≤ R$ 100 | Envia para API → APROVADO |
| Alimentação > R$ 100 | Envia para API → API retorna 400 com erro |

## Endpoint da API

| Método | Rota | Descrição |
|--------|------|------------|
| POST | `/api/despesas` | Registrar despesa |

### Requisição

```json
{
  "nomeFuncionario": "João Silva",
  "tipo": 1,
  "valor": 50.00
}
```

### Resposta de Sucesso (201)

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

### Resposta de Erro (400)

```json
{
  "type": "https://tools.ietf.org/html/rfc7807",
  "title": "Erro de negócio",
  "status": 400,
  "detail": "Despesa de alimentação acima do limite permitido (R$ 100,00). Valor apresentado: R$ 150,00",
  "instance": "/api/despesas"
}
```

## Próximos Passos para Implementação

1. Criar projeto Vite com React + TypeScript
2. Configurar TailwindCSS
3. Criar tipos TypeScript
4. Configurar Axios
5. Criar componentes (Form, Card, Alert)
6. Implementar lógica de integração
7. Testar integração com API

## Observações

- A API deve estar rodando em `http://localhost:5000` para o frontend funcionar
- O CORS já está habilitado por padrão no ASP.NET Core
- O frontend não tem autenticação (escopo simples para aula)