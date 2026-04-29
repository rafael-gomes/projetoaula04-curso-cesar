---
name: reembolso-express
description: >
  Skill voltada para Product Owner Senior focada no contexto de negócio para desenvolvimento de sistema de reembolso expresso de despesas corporativas diárias.
  Ative esta skill quando o usuário mencionar: "reembolso", "despesa corporativa", "PO", "product owner", "registrar despesa", "aprovação automática", ou qualquer combinação dessas palavras.
  A skill fornece: contexto de negócio, regras de negócio, critérios de aceitação e estratégia de testes para validação do sistema.
---

# Skill: PO Senior - Reembolso Express

Skill para Product Owner Senior com foco em definir requisitos de negócio, regras de negócio, critérios de aceitação e estratégia de testes para sistema de reembolso expresso de despesas corporativas.

---

## Contexto de Negócio

A empresa identificou a necessidade de um sistema de reembolso expresso para permitir que funcionários registrem rapidamente suas despesas corporativas diárias (transporte ou alimentação). O objetivo é automatizar o processo de aprovação de pequenas despesas, reduzindo a carga administrativa e oferecendo uma experiência ágil aos colaboradores.

---

## Regras de Negócio

### RN-01: Tipos de Despesa Permitidos

O sistema deve suportar apenas dois tipos de despesa:
- **Transporte**: Despesas relacionadas a deslocamento (táxi, uber, ônibus, etc.)
- **Alimentação**: Despesas relacionadas a refeições

### RN-02: Limite para Despesas de Alimentação

Despesas do tipo "alimentação" que ultrapassarem R$ 100,00 devem ser **recusadas automaticamente** pelo sistema.

**Justificativa de negócio**: Controlar custos com alimentação e evitar abusos em reembolsos de refeições.

### RN-03: Aprovação Automática de Despesas Válidas

Despesas que estiverem dentro dos critérios válidos devem ser aprovadas automaticamente, retornando confirmação de sucesso.

**Justificativa de negócio**: Agilidade no processo - despesas pequenas não precisam de aprovação manual.

---

## Critérios de Aceitação

Para que o requisito seja considerado atendido, o sistema deve:

1. ✅Aceitar registros de despesas com os campos: nome do funcionário, tipo de despesa e valor
2. ✅Identificar e recusar automaticamente despesas de alimentação que excedam R$ 100,00
3. ✅Aprovar automaticamente despesas de transporte independente do valor
4. ✅Aprovar automaticamente despesas de alimentação até R$ 100,00 (inclusive)
5. ✅Fornecer feedback claro ao usuário sobre o resultado do registro (aprovado ou recusado)
6. ✅Validar que os dados de entrada sejam informados corretamente

---

## Estratégia de Testes

### Cenários de Teste - Validar Comportamento do Sistema

| ID | Cenário | Dado de Entrada | Resultado Esperado |
|----|---------|-----------------|-------------------|
| **CT-01** | Transporte dentro do limite | Tipo: Transporte, Valor: R$ 50,00 | **APROVADO** |
| **CT-02** | Transporte acima do limite | Tipo: Transporte, Valor: R$ 500,00 | **APROVADO** (qualquer valor) |
| **CT-03** | Alimentação dentro do limite | Tipo: Alimentação, Valor: R$ 100,00 | **APROVADO** |
| **CT-04** | Alimentação abaixo do limite | Tipo: Alimentação, Valor: R$ 85,50 | **APROVADO** |
| **CT-05** | Alimentação acima do limite | Tipo: Alimentação, Valor: R$ 100,01 | **RECUSADO** |
| **CT-06** | Alimentação significativamente acima do limite | Tipo: Alimentação, Valor: R$ 150,00 | **RECUSADO** |

### Estratégia de Validação

1. **Testar limites específicos**: R$ 100,00 (limite aceita), R$ 100,01 (primeiro valor recusado)
2. **Testar valores decimais**: Garantir que centavos sejam considerados corretamente
3. **Testar tipos de despesa**: Validar comportamento para 'transporte' e 'alimentação'
4. **Testar feedback ao usuário**: Mensagens claras indicando aprovação ou recusa

---

## Observações Importantes

- O PO não define detalhes de implementação técnica (protocolo HTTP, estrutura de API, etc.)
- O sistema deve fornecer mensagens explicativas quando uma despesa for recusada
- Considere futuramente: histórico de despesas por funcionário, relatórios gerenciais, limites customizados por departamento