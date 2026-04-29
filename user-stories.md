# User Stories - Sistema Reembolso Express

## US 01: Registro de Despesa de Transporte

**COMO** um funcionário da empresa
**QUERO** registrar uma despesa de transporte
**PARA** obter reembolso rápido da despesa corporativa

### Cenário: Registro de despesa de transporte com valor baixo

- **DADO** que o funcionário está autenticado no sistema
- **QUANDO** ele registra uma despesa do tipo "Transporte" com valor de R$ 50,00
- **ENTÃO** o sistema deve aprovar automaticamente a despesa
- **E** retornar mensagem de sucesso

---

## US 02: Registro de Despesa de Alimentação dentro do Limite

**COMO** um funcionário da empresa
**QUERO** registrar uma despesa de alimentação
**PARA** obter reembolso de refeições corporativas

### Cenário: Registro de despesa de alimentação até R$ 100,00

- **DADO** que o funcionário está autenticado no sistema
- **QUANDO** ele registra uma despesa do tipo "Alimentação" com valor de R$ 85,50
- **ENTÃO** o sistema deve aprovar automaticamente a despesa
- **E** retornar mensagem de sucesso

---

## US 03: Recusa de Alimentação acima do Limite

**COMO** um funcionário da empresa
**QUERO** registrar uma despesa de alimentação acima do limite
**PARA** receber feedback sobre a impossibilidade de reembolso

### Cenário: Recusa automática de alimentação > R$ 100,00

- **DADO** que o funcionário está autenticado no sistema
- **QUANDO** ele registra uma despesa do tipo "Alimentação" com valor de R$ 150,00
- **ENTÃO** o sistema deve recusar automaticamente a despesa
- **E** retornar mensagem indicando a razão da recusa

---

## US 04: Validação de Dados Obrigatórios

**COMO** um funcionário da empresa
**QUERO** que o sistema valide os dados inseridos
**PARA** garantir informações completas no registro

### Cenário: Tentativa de registro com dados incompletos

- **DADO** que o funcionário está autenticado no sistema
- **QUANDO** ele tenta registrar uma despesa sem informar o tipo ou valor
- **ENTÃO** o sistema deve exibir mensagem de erro
- **E** solicitar os dados obrigatórios faltantes

---

## US 05: Feedback Claro do Resultado

**COMO** um funcionário da empresa
**QUERO** receber confirmação clara do registro
**PARA** saber o status do meu reembolso

### Cenário: Consulta de resultado após registro

- **DADO** que o funcionário registrou uma despesa válida
- **QUANDO** a operação de registro é finalizada
- **ENTÃO** o sistema deve apresentar feedback claro do resultado
- **E** indicando se foi "APROVADO" ou "RECUSADO"

---

## Mapeamento com Regras de Negócio

| User Story | Regra de Negócio | Critério de Aceitação |
|-----------|------------------|---------------------|
| US 01 | RN-03 | CA-03, CA-05 |
| US 02 | RN-03 | CA-04, CA-05 |
| US 03 | RN-02 | CA-02, CA-05 |
| US 04 | - | CA-06 |
| US 05 | - | CA-05 |

## Mapeamento com Cenários de Teste

| User Story | Cenário de Teste |
|-----------|-----------------|
| US 01 | CT-01, CT-02 |
| US 02 | CT-03, CT-04 |
| US 03 | CT-05, CT-06 |