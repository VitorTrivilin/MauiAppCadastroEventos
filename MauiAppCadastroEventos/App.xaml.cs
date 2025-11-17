using MauiAppCadastroEventos.Views;

namespace MauiAppCadastroEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new CadastroEventoPage()); // Set your main page here
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        window.Width = 400;
        window.Height = 600;
        return window;
    }
}