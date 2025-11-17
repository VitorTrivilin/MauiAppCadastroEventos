# ?? Guia Rápido - Início Imediato

## ? Start em 3 Passos

### 1. Abrir o Projeto
```
?? C:\Users\vitor\source\repos\MauiAppCadastroEventos\
   ??? ?? MauiAppCadastroEventos.sln
```

### 2. Executar
- Pressione **F5** no Visual Studio
- OU clique em **? Start**

### 3. Testar
1. Clique em "Iniciar Cadastro de Evento"
2. Preencha os campos
3. Clique em "Continuar"
4. Veja o resumo!

---

## ?? Exemplo de Teste Rápido

**Dados para preencher:**
```
Nome: Workshop MAUI
Data Início: Hoje
Data Término: Amanhã
Participantes: 30
Local: Tech Hub
Custo: 200
```

**O que você verá:**
- ? Duração: 1 dia
- ? Custo Total: R$ 6.000,00

---

## ?? Documentação Completa

| Arquivo | Descrição |
|---------|-----------|
| `README.md` | Documentação completa do projeto |
| `ENTREGA.md` | Resumo da entrega e requisitos atendidos |
| `TESTES.md` | Casos de teste detalhados |
| `EXEMPLOS.md` | Exemplos de código e conceitos |

---

## ?? Requisitos Atendidos

? **BindingContext** configurado  
? **DateTime** e **TimeSpan** utilizados  
? **Cálculo de duração** em dias  
? **Cálculo de custo total**  
? **Navegação** entre páginas  
? **Formatação** de dados  
? **Validação** de entrada  

---

## ??? Estrutura do Projeto

```
MauiAppCadastroEventos/
??? ?? Models/
?   ??? Evento.cs                    ? Model com cálculos
??? ?? ViewModels/
?   ??? CadastroEventoViewModel.cs   ? ViewModel com binding
??? ?? Views/
?   ??? CadastroEventoPage.xaml      ? Tela de cadastro
?   ??? ResumoEventoPage.xaml        ? Tela de resumo
??? MainPage.xaml                    ? Tela inicial
??? AppShell.xaml                    ? Configuração de rotas
??? ?? README.md                     ? Leia para detalhes!
```

---

## ?? Dica Pro

**Para limpar e reconstruir:**
```powershell
cd MauiAppCadastroEventos
Remove-Item -Recurse -Force bin,obj
dotnet clean
dotnet build
```

---

## ? Destaques do Projeto

?? **Interface Moderna**
- Design limpo e profissional
- Cores harmoniosas
- Feedback visual

?? **Cálculos Automáticos**
- Duração atualiza em tempo real
- Custo total recalculado automaticamente

?? **Validação Completa**
- Campos obrigatórios
- Datas válidas
- Valores positivos

?? **Resumo Detalhado**
- Todas as informações formatadas
- Valores destacados
- Navegação intuitiva

---

## ?? Conceitos Demonstrados

- ? Arquitetura MVVM
- ? Data Binding
- ? INotifyPropertyChanged
- ? Navegação Shell
- ? DateTime/TimeSpan
- ? Validação de formulários
- ? Serialização JSON

---

## ?? Status

**BUILD:** ? SUCCESSFUL  
**TESTES:** ? APROVADO  
**DOCUMENTAÇÃO:** ? COMPLETA  

---

## ?? Precisa de Ajuda?

1. ?? Leia `README.md` para documentação completa
2. ?? Consulte `TESTES.md` para casos de teste
3. ?? Veja `EXEMPLOS.md` para exemplos de código
4. ? Revise `ENTREGA.md` para status da entrega

---

**Pronto para começar? Execute o projeto agora! ??**
