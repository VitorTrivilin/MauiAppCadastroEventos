# Sistema de Cadastro de Eventos - .NET MAUI

## ?? Descrição do Projeto

Aplicativo desenvolvido em **.NET MAUI** para cadastro e gerenciamento de eventos. O sistema permite registrar informações completas sobre eventos, incluindo cálculos automáticos de duração e custos totais.

## ? Funcionalidades

### Cadastro de Eventos
- ? Nome do evento
- ? Data de início e término
- ? Número de participantes
- ? Local do evento
- ? Custo por participante

### Cálculos Automáticos
- ?? **Duração do evento** em dias (usando `DateTime` e `TimeSpan`)
- ?? **Custo total** do evento (participantes × custo por participante)

### Navegação
- ?? Tela de cadastro com validação de dados
- ?? Tela de resumo com todas as informações formatadas

## ??? Arquitetura do Projeto

### Estrutura de Pastas

```
MauiAppCadastroEventos/
??? Models/
?   ??? Evento.cs                      # Model com propriedades e cálculos
??? ViewModels/
?   ??? CadastroEventoViewModel.cs     # ViewModel com INotifyPropertyChanged
??? Views/
?   ??? CadastroEventoPage.xaml        # Tela de cadastro
?   ??? CadastroEventoPage.xaml.cs
?   ??? ResumoEventoPage.xaml          # Tela de resumo
?   ??? ResumoEventoPage.xaml.cs
??? MainPage.xaml                      # Tela inicial
??? MainPage.xaml.cs
??? AppShell.xaml                      # Configuração de rotas
??? App.xaml                           # Configuração do app
```

## ?? Componentes Principais

### 1. Model - `Evento.cs`

```csharp
public class Evento
{
    // Propriedades básicas
    public string NomeEvento { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public int NumeroParticipantes { get; set; }
    public string LocalEvento { get; set; }
    public decimal CustoPorParticipante { get; set; }

    // Cálculo de duração usando DateTime e TimeSpan
    public int DuracaoEmDias
    {
        get
        {
            TimeSpan duracao = DataTermino - DataInicio;
            return (int)duracao.TotalDays;
        }
    }

    // Cálculo de custo total
    public decimal CustoTotal
    {
        get => CustoPorParticipante * NumeroParticipantes;
    }
}
```

**Requisitos atendidos:**
- ? Propriedades conforme especificação
- ? Cálculo de duração usando `DateTime` e `TimeSpan`
- ? Cálculo de custo total baseado em participantes

### 2. ViewModel - `CadastroEventoViewModel.cs`

```csharp
public class CadastroEventoViewModel : INotifyPropertyChanged
{
    private Evento _evento;

    // Propriedades com notificação de mudanças
    public string NomeEvento { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    // ... outras propriedades

    // Propriedades calculadas
    public int DuracaoEmDias => _evento.DuracaoEmDias;
    public decimal CustoTotal => _evento.CustoTotal;

    public event PropertyChangedEventHandler? PropertyChanged;
}
```

**Recursos:**
- ? Implementa `INotifyPropertyChanged`
- ? Atualização automática de valores calculados
- ? Binding bidirecional com a interface

### 3. Tela de Cadastro - `CadastroEventoPage.xaml`

**Componentes da interface:**
- `Entry` para nome e local
- `DatePicker` para datas de início e término
- `Entry` com teclado numérico para participantes e custo
- `Frame` com exibição dinâmica da duração
- `Frame` com exibição dinâmica do custo total
- Botões "Continuar" e "Limpar"

**BindingContext:**
```csharp
public CadastroEventoPage()
{
    InitializeComponent();
    _viewModel = new CadastroEventoViewModel();
    BindingContext = _viewModel; // ? Requisito atendido
}
```

**Validações implementadas:**
- Nome do evento não pode estar vazio
- Data de término deve ser após data de início
- Número de participantes deve ser maior que zero
- Local do evento não pode estar vazio
- Custo não pode ser negativo

### 4. Tela de Resumo - `ResumoEventoPage.xaml`

**Informações exibidas:**
- Nome do evento
- Data de início (formato: `dd/MM/yyyy`)
- Data de término (formato: `dd/MM/yyyy`)
- Duração em dias (calculado automaticamente)
- Local do evento
- Número de participantes
- Custo por participante (formato: `R$ 0.00`)
- **Custo Total** (destaque visual em vermelho)

## ?? Como Executar

### Pré-requisitos
- Visual Studio 2022 (17.8 ou superior)
- .NET 9 SDK
- Workload do .NET MAUI instalado

### Passos para execução

1. **Clone ou abra o projeto:**
```bash
cd C:\Users\vitor\source\repos\MauiAppCadastroEventos
```

2. **Restaure os pacotes:**
```bash
dotnet restore
```

3. **Compile o projeto:**
```bash
dotnet build
```

4. **Execute no Visual Studio:**
   - Abra `MauiAppCadastroEventos.sln`
   - Selecione a plataforma alvo (Windows, Android, iOS, ou MacCatalyst)
   - Pressione F5 ou clique em "Start"

## ?? Fluxo de Uso

1. **Tela Inicial**
   - Clique em "Iniciar Cadastro de Evento"

2. **Tela de Cadastro**
   - Preencha todos os campos obrigatórios
   - Observe a duração calculada automaticamente
   - Observe o custo total atualizado em tempo real
   - Clique em "Continuar" para prosseguir

3. **Tela de Resumo**
   - Visualize todas as informações do evento
   - Veja a duração calculada em dias
   - Veja o custo total formatado
   - Opções: "Cadastrar Novo Evento" ou "Voltar"

## ?? Design e Interface

### Cores utilizadas
- **Primária:** `#512BD4` (roxo)
- **Destaque:** `#FF6B6B` (vermelho para custo total)
- **Neutra:** `#E0E0E0` (cinza claro)
- **Texto secundário:** `#999999`

### Componentes visuais
- Frames com sombra para destaque
- Separadores (BoxView) entre seções
- Botões com cantos arredondados
- Layout responsivo com ScrollView

## ?? Tecnologias e Conceitos Utilizados

### Classes .NET
- ? `DateTime` - Manipulação de datas
- ? `TimeSpan` - Cálculo de diferença entre datas
- ? `INotifyPropertyChanged` - Notificação de mudanças

### Padrões e Práticas
- **MVVM** (Model-View-ViewModel)
- **Data Binding** com `BindingContext`
- **Navigation** com Shell
- **Serialização JSON** para passagem de dados
- **Validação de entrada** do usuário

### Componentes MAUI
- `ContentPage`
- `ScrollView`
- `VerticalStackLayout`
- `Entry`
- `DatePicker`
- `Label`
- `Button`
- `Frame`
- `BoxView`

## ?? Requisitos Atendidos

### ? Requisito 1: BindingContext
- Model `Evento` com todas as propriedades solicitadas
- Lógica de cálculo de duração (DateTime + TimeSpan)
- Lógica de cálculo de custo total
- BindingContext configurado na página de cadastro

### ? Requisito 2: DateTime e TimeSpan
```csharp
public int DuracaoEmDias
{
    get
    {
        TimeSpan duracao = DataTermino - DataInicio;
        return (int)duracao.TotalDays;
    }
}
```

### ? Requisito 3: Navegação e Resumo
- Dados serializados em JSON
- Navegação via Shell
- Todas as informações formatadas corretamente
- Custo total calculado e exibido

## ?? Troubleshooting

### Erro de compilação XAML
Se encontrar erros de "Invalid character in encoding":
```bash
cd MauiAppCadastroEventos
Remove-Item -Recurse -Force bin,obj
dotnet clean
dotnet build
```

### Propriedades inacessíveis
Certifique-se de que todas as propriedades na classe `Evento` são `public`.

## ?? Licença

Este projeto foi desenvolvido para fins educacionais.

## ????? Autor

Desenvolvido como parte de uma atividade de .NET MAUI.

---

**Versão:** 1.0  
**Framework:** .NET 9  
**Plataformas:** Windows, Android, iOS, MacCatalyst
