# Guia de Teste - Sistema de Cadastro de Eventos

## ?? Casos de Teste

### Teste 1: Evento de Conferência Tecnológica

**Dados de entrada:**
- **Nome do evento:** Conferência .NET 2024
- **Data de início:** 15/12/2024
- **Data de término:** 18/12/2024
- **Número de participantes:** 150
- **Local do evento:** São Paulo Convention Center
- **Custo por participante:** R$ 450,00

**Resultados esperados:**
- **Duração:** 3 dias
- **Custo Total:** R$ 67.500,00

---

### Teste 2: Workshop de Final de Semana

**Dados de entrada:**
- **Nome do evento:** Workshop de MAUI
- **Data de início:** 01/02/2025
- **Data de término:** 02/02/2025
- **Número de participantes:** 30
- **Local do evento:** Tech Hub Rio de Janeiro
- **Custo por participante:** R$ 200,00

**Resultados esperados:**
- **Duração:** 1 dia
- **Custo Total:** R$ 6.000,00

---

### Teste 3: Evento de Longa Duração

**Dados de entrada:**
- **Nome do evento:** Curso Intensivo de Desenvolvimento Mobile
- **Data de início:** 10/01/2025
- **Data de término:** 31/01/2025
- **Número de participantes:** 25
- **Local do evento:** Online
- **Custo por participante:** R$ 1.200,00

**Resultados esperados:**
- **Duração:** 21 dias
- **Custo Total:** R$ 30.000,00

---

### Teste 4: Evento Gratuito

**Dados de entrada:**
- **Nome do evento:** Meetup Mensal de Desenvolvedores
- **Data de início:** 20/03/2025
- **Data de término:** 20/03/2025
- **Número de participantes:** 50
- **Local do evento:** Auditório Municipal
- **Custo por participante:** R$ 0,00

**Resultados esperados:**
- **Duração:** 0 dias
- **Custo Total:** R$ 0,00

---

## ? Checklist de Validações

### Validações que devem passar:
- [x] Nome preenchido
- [x] Data de término posterior à data de início
- [x] Número de participantes maior que zero
- [x] Local preenchido
- [x] Custo não negativo

### Validações que devem falhar (esperado):

#### Teste Negativo 1: Nome vazio
- Nome: (vazio)
- Mensagem esperada: "Por favor, preencha o nome do evento."

#### Teste Negativo 2: Datas inválidas
- Data início: 20/12/2024
- Data término: 15/12/2024 (antes do início)
- Mensagem esperada: "A data de término deve ser após a data de início."

#### Teste Negativo 3: Zero participantes
- Número de participantes: 0
- Mensagem esperada: "O número de participantes deve ser maior que zero."

#### Teste Negativo 4: Local vazio
- Local: (vazio)
- Mensagem esperada: "Por favor, preencha o local do evento."

#### Teste Negativo 5: Custo negativo
- Custo por participante: -100
- Mensagem esperada: "O custo por participante não pode ser negativo."

---

## ?? Verificações na Tela de Resumo

### Formatação correta:
- ? Datas no formato `dd/MM/yyyy`
- ? Valores monetários no formato `R$ 0.00`
- ? Duração exibida como "X dia(s)"
- ? Todos os campos preenchidos visíveis
- ? Custo total em destaque

### Funcionalidade dos botões:
- ? "Cadastrar Novo Evento" ? retorna à tela de cadastro limpa
- ? "Voltar" ? retorna à página anterior

---

## ?? Teste de Atualização em Tempo Real

### Na tela de cadastro, observe:

1. **Ao alterar a Data de Término:**
   - A duração em dias deve atualizar automaticamente

2. **Ao alterar o Número de Participantes:**
   - O custo total deve recalcular automaticamente

3. **Ao alterar o Custo por Participante:**
   - O custo total deve recalcular automaticamente

### Exemplo de teste interativo:
1. Defina Data início: 01/01/2025
2. Defina Data término: 05/01/2025
3. **Verificar:** Duração = 4 dias
4. Defina Participantes: 10
5. Defina Custo: R$ 100,00
6. **Verificar:** Custo Total = R$ 1.000,00
7. Altere Participantes para: 20
8. **Verificar:** Custo Total = R$ 2.000,00 (atualizado automaticamente)

---

## ?? Testes de Usabilidade

### Navegação:
- [ ] Navegar da tela inicial para cadastro
- [ ] Preencher formulário completo
- [ ] Navegar para a tela de resumo
- [ ] Retornar ao cadastro usando "Cadastrar Novo Evento"
- [ ] Verificar que o formulário está limpo

### Botão Limpar:
- [ ] Preencher todos os campos
- [ ] Clicar em "Limpar"
- [ ] Verificar que todos os campos foram resetados

---

## ?? Plataformas para Teste

### Teste em diferentes plataformas:
- [ ] Windows
- [ ] Android
- [ ] iOS (se disponível)
- [ ] MacCatalyst (se disponível)

### Teste em diferentes resoluções:
- [ ] Telefone (tela pequena)
- [ ] Tablet (tela média)
- [ ] Desktop (tela grande)

---

## ?? Relatório de Teste

**Data do teste:** ___/___/______

**Plataforma:** ______________

**Resultado:** 
- [ ] Todos os testes passaram
- [ ] Alguns testes falharam (detalhar abaixo)

**Observações:**
_________________________________________________________________
_________________________________________________________________
_________________________________________________________________

**Testador:** _________________________
