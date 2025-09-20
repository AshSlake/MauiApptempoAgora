using MauiApptempoAgora.Models;
using MauiApptempoAgora.Services;

namespace MauiApptempoAgora
{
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

                if (string.IsNullOrEmpty(txt_cidade.Text))
                {
                    lbs_res.Text = "Preencha a Cidade";
                    return;
                }

                Tempo? tempo = await DataService.GetPrevisao(txt_cidade.Text);

                if (tempo == null)
                {
                    lbs_res.Text = "Nenhum dado para essa Cidade";
                    return;
                }

                string dados_previsao = "";
                dados_previsao = $"Latitude: {tempo.lat} \n" +
                                 $"Longitude: {tempo.lon} \n" +
                                 $"Nascer do Sol: {tempo.sunrise} \n" +
                                 $"Temp max.: {tempo.temp_max} \n" +
                                 $"Temp min.: {tempo.temp_min} \n" +
                                 $"Condição Atual do Tempo: {tempo.description} \n" +
                                 $"Velocidade do Vento: {tempo.speed} \n" +
                                 $"Visibilidade: {tempo.visibility}";


                lbs_res.Text = dados_previsao;
            }
            catch (Exception ex)
            {
                {
                    await DisplayAlert("Erro!", ex.Message, "ok");
                }
            }
        }
    }
}
