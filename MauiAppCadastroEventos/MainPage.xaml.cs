using MauiAppCadastroEventos.Views;

namespace MauiAppCadastroEventos
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCadastrarEventoClicked(object sender, EventArgs e)
        {
//            await Shell.Current.GoToAsync("cadastroeventos");
            try
            {
                

                await Navigation.PushAsync(new CadastroEventoPage()
                {
                    //BindingContext = h
                });

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }
}
    