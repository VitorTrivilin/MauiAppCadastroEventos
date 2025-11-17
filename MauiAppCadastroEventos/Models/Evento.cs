namespace MauiAppCadastroEventos.Models;

public class Evento
{
    public string NomeEvento { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public int NumeroParticipantes { get; set; }
    public string LocalEvento { get; set; }
    public decimal CustoPorParticipante { get; set; }


    public int DuracaoEmDias
    {
        get
        {
            TimeSpan duracao = DataTermino - DataInicio;
            return (int)duracao.TotalDays;
        }
    }

    public decimal CustoTotal
    {
        get => CustoPorParticipante * NumeroParticipantes;
    }

    public Evento()
    {
        NomeEvento = string.Empty;
        LocalEvento = string.Empty;
        DataInicio = DateTime.Now;
        DataTermino = DateTime.Now.AddDays(1);
        NumeroParticipantes = 0;
        CustoPorParticipante = 0;
    }
}
