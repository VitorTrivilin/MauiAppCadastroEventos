# ?? Exemplos de Código - Conceitos Principais

Este documento destaca os principais conceitos e implementações do projeto.

---

## 1?? BindingContext - Associação de Dados

### Como o BindingContext foi implementado:

**No code-behind da página (`CadastroEventoPage.xaml.cs`):**

```csharp
public partial class CadastroEventoPage : ContentPage
{
    private CadastroEventoViewModel _viewModel;

    public CadastroEventoPage()
    {
        InitializeComponent();
        
        // Criando a ViewModel
        _viewModel = new CadastroEventoViewModel();
        
        // ? ASSOCIANDO O BindingContext
        BindingContext = _viewModel;
    }
}
```

**No XAML (`CadastroEventoPage.xaml`):**

```xaml
<!-- Os controles se conectam automaticamente às propriedades da ViewModel -->
<Entry 
    x:Name="NomeEventoEntry"
    Placeholder="Digite o nome do evento"
    Text="{Binding NomeEvento}" />  <!-- ? Binding com propriedade NomeEvento -->

<DatePicker 
    x:Name="DataInicioDatePicker"
    Date="{Binding DataInicio}" />  <!-- ? Binding com propriedade DataInicio -->

<!-- Exibição de propriedade calculada -->
<Label 
    Text="{Binding DuracaoEmDias, StringFormat='Duracao: {0} dia(s)'}" />
```

**Resultado:**
- Quando o usuário digita no `Entry`, a propriedade `NomeEvento` na ViewModel é atualizada automaticamente
- Quando a ViewModel muda `DuracaoEmDias`, o `Label` é atualizado automaticamente

---

## 2?? DateTime e TimeSpan - Cálculo de Duração

### Implementação do cálculo de duração:

**Na classe Model (`Evento.cs`):**

```csharp
public class Evento
{
    // Propriedades de data
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }

    /// <summary>
    /// Calcula a duração do evento em dias usando DateTime e TimeSpan
    /// </summary>
    public int DuracaoEmDias
    {
        get
        {
            // ? USANDO DateTime para calcular diferença
            TimeSpan duracao = DataTermino - DataInicio;
            
            // ? USANDO TimeSpan para obter total de dias
            return (int)duracao.TotalDays;
        }
    }
}
```

**Exemplo de uso:**

```csharp
var evento = new Evento
{
    DataInicio = new DateTime(2025, 1, 10),   // 10/01/2025
    DataTermino = new DateTime(2025, 1, 15)   // 15/01/2025
};

// A propriedade DuracaoEmDias calcula automaticamente
int duracao = evento.DuracaoEmDias;  // Resultado: 5 dias
```

**Explicação técnica:**
1. `DataTermino - DataInicio` retorna um objeto `TimeSpan`
2. `TimeSpan` representa um intervalo de tempo
3. `.TotalDays` converte o intervalo para número de dias
4. `(int)` converte para número inteiro

---

## 3?? INotifyPropertyChanged - Notificação de Mudanças

### Como funciona a notificação automática:

**Na ViewModel (`CadastroEventoViewModel.cs`):**

```csharp
public class CadastroEventoViewModel : INotifyPropertyChanged
{
    private Evento _evento;

    // ? Evento que notifica mudanças
    public event PropertyChangedEventHandler? PropertyChanged;

    // Propriedade com notificação
    public int NumeroParticipantes
    {
        get => _evento.NumeroParticipantes;
        set
        {
            if (_evento.NumeroParticipantes != value)
            {
                _evento.NumeroParticipantes = value;
                
                // ? Notifica que NumeroParticipantes mudou
                OnPropertyChanged(nameof(NumeroParticipantes));
                
                // ? Notifica que CustoTotal também mudou (dependente)
                OnPropertyChanged(nameof(CustoTotal));
            }
        }
    }

    public decimal CustoTotal => _evento.CustoTotal;

    // Método que dispara a notificação
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

**Resultado:**
- Quando `NumeroParticipantes` muda, a interface atualiza automaticamente
- `CustoTotal` também é recalculado e exibido automaticamente

---

## 4?? Propriedades Calculadas

### Cálculo automático de valores:

**Custo Total na Model (`Evento.cs`):**

```csharp
public class Evento
{
    public int NumeroParticipantes { get; set; }
    public decimal CustoPorParticipante { get; set; }

    /// <summary>
    /// Calcula o custo total do evento
    /// </summary>
    public decimal CustoTotal
    {
        get => CustoPorParticipante * NumeroParticipantes;
    }
}
```

**Exemplo:**

```csharp
var evento = new Evento
{
    NumeroParticipantes = 50,
    CustoPorParticipante = 100.00m
};

decimal total = evento.CustoTotal;  // Resultado: 5000.00
```

**No XAML:**

```xaml
<!-- Exibição formatada do custo total -->
<Label 
    Text="{Binding CustoTotal, StringFormat='Total: R$ {0:F2}'}" 
    FontSize="18" />
```

**Resultado na tela:** "Total: R$ 5000.00"

---

## 5?? Validação de Dados

### Implementação das validações:

**No code-behind (`CadastroEventoPage.xaml.cs`):**

```csharp
private async void OnContinuarClicked(object sender, EventArgs e)
{
    // ? Validação: Nome não pode estar vazio
    if (string.IsNullOrWhiteSpace(_viewModel.NomeEvento))
    {
        await DisplayAlert("Erro", "Por favor, preencha o nome do evento.", "OK");
        return;
    }

    // ? Validação: Data término deve ser após data início
    if (_viewModel.DataInicio >= _viewModel.DataTermino)
    {
        await DisplayAlert("Erro", "A data de término deve ser após a data de início.", "OK");
        return;
    }

    // ? Validação: Número de participantes deve ser maior que zero
    if (_viewModel.NumeroParticipantes <= 0)
    {
        await DisplayAlert("Erro", "O número de participantes deve ser maior que zero.", "OK");
        return;
    }

    // ? Validação: Local não pode estar vazio
    if (string.IsNullOrWhiteSpace(_viewModel.LocalEvento))
    {
        await DisplayAlert("Erro", "Por favor, preencha o local do evento.", "OK");
        return;
    }

    // ? Validação: Custo não pode ser negativo
    if (_viewModel.CustoPorParticipante < 0)
    {
        await DisplayAlert("Erro", "O custo por participante não pode ser negativo.", "OK");
        return;
    }

    // Se todas as validações passarem, prossegue com a navegação
    await NavigarParaResumo();
}
```

---

## 6?? Navegação e Passagem de Dados

### Como os dados são passados entre páginas:

**Serialização e navegação:**

```csharp
private async void OnContinuarClicked(object sender, EventArgs e)
{
    // Validações...

    // ? Serializa o objeto Evento em JSON
    string eventoJson = System.Text.Json.JsonSerializer.Serialize(_viewModel.Evento);
    
    // ? Codifica para uso em URL
    string eventoEncoded = Uri.EscapeDataString(eventoJson);
    
    // ? Navega passando dados via query string
    await Shell.Current.GoToAsync($"resumoeventos?eventoJson={eventoEncoded}");
}
```

**Recebimento na página de destino:**

```csharp
protected override void OnNavigatedTo(NavigatedToEventArgs args)
{
    base.OnNavigatedTo(args);

    // ? Recupera a query string
    if (Shell.Current.CurrentState.Location.OriginalString.Contains("eventoJson="))
    {
        var query = Uri.UnescapeDataString(Shell.Current.CurrentState.Location.OriginalString);
        var jsonStart = query.IndexOf("eventoJson=") + "eventoJson=".Length;
        var eventoJson = query.Substring(jsonStart);

        // ? Desserializa o JSON de volta para objeto
        _evento = JsonSerializer.Deserialize<Evento>(eventoJson);
        
        if (_evento != null)
        {
            ExibirDadosEvento();
        }
    }
}
```

---

## 7?? Formatação de Dados

### Como formatar diferentes tipos de dados:

**Datas:**

```csharp
// Formato: dd/MM/yyyy
DataInicioLabel.Text = _evento.DataInicio.ToString("dd/MM/yyyy");
// Resultado: "15/12/2024"
```

**Valores monetários:**

```csharp
// Formato: R$ com 2 casas decimais
CustoPorParticipanteLabel.Text = $"R$ {_evento.CustoPorParticipante:F2}";
// Resultado: "R$ 450.00"
```

**No XAML com StringFormat:**

```xaml
<!-- Formatação inline -->
<Label Text="{Binding CustoTotal, StringFormat='Total: R$ {0:F2}'}" />
<!-- Resultado: "Total: R$ 67500.00" -->

<Label Text="{Binding DuracaoEmDias, StringFormat='Duracao: {0} dia(s)'}" />
<!-- Resultado: "Duracao: 3 dia(s)" -->
```

---

## 8?? Configuração de Rotas no Shell

### Registrando páginas para navegação:

**No AppShell.xaml:**

```xaml
<Shell ...>
    <TabBar>
        <!-- Página inicial -->
        <ShellContent
            Title="Home"
            ContentTemplate="{DataTemplate local:MainPage}"
            Route="MainPage" />

        <!-- ? Página de cadastro -->
        <ShellContent
            Title="Cadastro"
            ContentTemplate="{DataTemplate views:CadastroEventoPage}"
            Route="cadastroeventos" />
    </TabBar>

    <!-- ? Página de resumo (sem aparecer na TabBar) -->
    <ShellContent
        Title="Resumo"
        ContentTemplate="{DataTemplate views:ResumoEventoPage}"
        Route="resumoeventos" />
</Shell>
```

**Navegação programática:**

```csharp
// Navega para a página de cadastro
await Shell.Current.GoToAsync("cadastroeventos");

// Navega para a página de resumo com parâmetros
await Shell.Current.GoToAsync($"resumoeventos?eventoJson={data}");

// Volta para a página anterior
await Shell.Current.GoToAsync("..");
```

---

## ?? Conceitos-Chave Resumidos

| Conceito | Onde Usar | Benefício |
|----------|-----------|-----------|
| **BindingContext** | Conectar View e ViewModel | Sincronização automática de dados |
| **DateTime** | Armazenar datas | Manipulação precisa de datas |
| **TimeSpan** | Calcular diferenças | Cálculos de duração |
| **INotifyPropertyChanged** | ViewModel | Atualização automática da UI |
| **Propriedades Calculadas** | Model/ViewModel | Valores derivados automaticamente |
| **Validação** | Code-behind | Garantir dados consistentes |
| **Serialização JSON** | Passagem de dados | Transferir objetos entre páginas |
| **StringFormat** | XAML | Formatação declarativa |

---

## ?? Referências de Código

- **Model:** `MauiAppCadastroEventos/Models/Evento.cs`
- **ViewModel:** `MauiAppCadastroEventos/ViewModels/CadastroEventoViewModel.cs`
- **View Cadastro:** `MauiAppCadastroEventos/Views/CadastroEventoPage.xaml`
- **Code-behind Cadastro:** `MauiAppCadastroEventos/Views/CadastroEventoPage.xaml.cs`
- **View Resumo:** `MauiAppCadastroEventos/Views/ResumoEventoPage.xaml`
- **Code-behind Resumo:** `MauiAppCadastroEventos/Views/ResumoEventoPage.xaml.cs`
- **Shell:** `MauiAppCadastroEventos/AppShell.xaml`

---

**Este documento serve como referência rápida dos principais conceitos implementados no projeto.**
