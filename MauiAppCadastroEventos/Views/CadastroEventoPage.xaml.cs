using MauiAppCadastroEventos.ViewModels;
using MauiAppCadastroEventos.Views;
using MauiAppCadastroEventos.Models;



namespace MauiAppCadastroEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    private CadastroEventoViewModel _viewModel;

    public CadastroEventoPage()
    {
        InitializeComponent();
        _viewModel = new CadastroEventoViewModel();
        BindingContext = _viewModel;
    }

    private async void OnContinuarClicked(object sender, EventArgs e)
    {
        // Validação básica
        if (string.IsNullOrWhiteSpace(_viewModel.NomeEvento))
        {
            await DisplayAlert("Erro", "Por favor, preencha o nome do evento.", "OK");
            return;
        }

        if (_viewModel.DataInicio >= _viewModel.DataTermino)
        {
            await DisplayAlert("Erro", "A data de término deve ser após a data de início.", "OK");
            return;
        }

        if (_viewModel.NumeroParticipantes <= 0)
        {
            await DisplayAlert("Erro", "O número de participantes deve ser maior que zero.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(_viewModel.LocalEvento))
        {
            await DisplayAlert("Erro", "Por favor, preencha o local do evento.", "OK");
            return;
        }

        if (_viewModel.CustoPorParticipante < 0)
        {
            await DisplayAlert("Erro", "O custo por participante não pode ser negativo.", "OK");
            return;
        }

        try
        {
            var evento = new Evento
            {
                NomeEvento = _viewModel.NomeEvento,
                DataInicio = _viewModel.DataInicio,
                DataTermino = _viewModel.DataTermino,
                NumeroParticipantes = _viewModel.NumeroParticipantes,
                LocalEvento = _viewModel.LocalEvento,
                CustoPorParticipante = _viewModel.CustoPorParticipante
            };

            await Navigation.PushAsync(new ResumoEventoPage(evento));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private void OnLimparClicked(object sender, EventArgs e)
    {
        _viewModel.NomeEvento = string.Empty;
        _viewModel.DataInicio = DateTime.Now;
        _viewModel.DataTermino = DateTime.Now.AddDays(1);
        _viewModel.NumeroParticipantes = 0;
        _viewModel.LocalEvento = string.Empty;
        _viewModel.CustoPorParticipante = 0;
    }
}
