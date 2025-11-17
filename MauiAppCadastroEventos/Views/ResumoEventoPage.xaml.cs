using MauiAppCadastroEventos.Models;

namespace MauiAppCadastroEventos.Views;

public partial class ResumoEventoPage : ContentPage
{
    private Evento? _evento;

    public ResumoEventoPage(Evento evento)
    {
        InitializeComponent();
        _evento = evento;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        if (_evento != null)
        {
            ExibirDadosEvento();
        }
    }

    private void ExibirDadosEvento()
    {
        if (_evento != null)
        {
            NomeEventoLabel.Text = _evento.NomeEvento;
            DataInicioLabel.Text = _evento.DataInicio.ToString("dd/MM/yyyy");
            DataTerminoLabel.Text = _evento.DataTermino.ToString("dd/MM/yyyy");
            DuracaoLabel.Text = $"{_evento.DuracaoEmDias} dia(s)";
            LocalEventoLabel.Text = _evento.LocalEvento;
            NumeroParticipantesLabel.Text = _evento.NumeroParticipantes.ToString();
            CustoPorParticipanteLabel.Text = $"R$ {_evento.CustoPorParticipante:F2}";
            CustoTotalLabel.Text = $"R$ {_evento.CustoTotal:F2}";
        }
    }

    private async void OnNovoEventoClicked(object sender, EventArgs e)
    {
        // Navegar de volta para a página de cadastro (volta para o início da pilha)
        await Navigation.PopToRootAsync();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        // Voltar para a página anterior
        await Navigation.PopAsync();
    }
}
