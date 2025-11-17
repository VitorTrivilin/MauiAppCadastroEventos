using System.ComponentModel;
using MauiAppCadastroEventos.Models;

namespace MauiAppCadastroEventos.ViewModels;

public class CadastroEventoViewModel : INotifyPropertyChanged
{
    private Evento _evento;

    public string NomeEvento
    {
        get => _evento.NomeEvento;
        set
        {
            if (_evento.NomeEvento != value)
            {
                _evento.NomeEvento = value;
                OnPropertyChanged(nameof(NomeEvento));
            }
        }
    }

    public DateTime DataInicio
    {
        get => _evento.DataInicio;
        set
        {
            if (_evento.DataInicio != value)
            {
                _evento.DataInicio = value;
                OnPropertyChanged(nameof(DataInicio));
                OnPropertyChanged(nameof(DuracaoEmDias));
            }
        }
    }

    public DateTime DataTermino
    {
        get => _evento.DataTermino;
        set
        {
            if (_evento.DataTermino != value)
            {
                _evento.DataTermino = value;
                OnPropertyChanged(nameof(DataTermino));
                OnPropertyChanged(nameof(DuracaoEmDias));
            }
        }
    }

    public int NumeroParticipantes
    {
        get => _evento.NumeroParticipantes;
        set
        {
            if (_evento.NumeroParticipantes != value)
            {
                _evento.NumeroParticipantes = value;
                OnPropertyChanged(nameof(NumeroParticipantes));
                OnPropertyChanged(nameof(CustoTotal));
            }
        }
    }

    public string LocalEvento
    {
        get => _evento.LocalEvento;
        set
        {
            if (_evento.LocalEvento != value)
            {
                _evento.LocalEvento = value;
                OnPropertyChanged(nameof(LocalEvento));
            }
        }
    }

    public decimal CustoPorParticipante
    {
        get => _evento.CustoPorParticipante;
        set
        {
            if (_evento.CustoPorParticipante != value)
            {
                _evento.CustoPorParticipante = value;
                OnPropertyChanged(nameof(CustoPorParticipante));
                OnPropertyChanged(nameof(CustoTotal));
            }
        }
    }

    public int DuracaoEmDias => _evento.DuracaoEmDias;

    public decimal CustoTotal => _evento.CustoTotal;

    public Evento Evento => _evento;

    public CadastroEventoViewModel()
    {
        _evento = new Evento();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
