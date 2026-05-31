using Cadastroeventos.Models;

namespace Cadastroeventos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Evento evento = new Evento
            {
                NomeEvento = txtNome.Text,
                DataInicio = dtInicio.Date ?? DateTime.Now,
                DataTermino = dtFim.Date ?? DateTime.Now,
                NumeroParticipantes = Convert.ToInt32(stpParticipantes.Value),
                LocalEvento = txtLocal.Text,
                CustoPorParticipante = Convert.ToDouble(txtCusto.Text)
            };

            await Navigation.PushAsync(
                new Resumoevento()
                {
                    BindingContext = evento
                });
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erro",
                ex.Message,
                "OK");
        }
    }
}