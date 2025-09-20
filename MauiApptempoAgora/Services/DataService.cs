
using MauiApptempoAgora.Models;
using Newtonsoft.Json.Linq;


namespace MauiApptempoAgora.Services
{
    public class DataService
    {
        public async static Task<Tempo?> GetPrevisao(String cidade)
        {
            Tempo? tempo = null;
            try
            {
                
                String api_key = "a24a7fbb7dbed94f111f5bb64eae6dd7";
                String url = $"https://api.openweathermap.org/data/2.5/weather?" +
                    $"q={cidade}&units=metric&appid={api_key}";

                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage resp = await client.GetAsync(url);


                    if (resp.IsSuccessStatusCode)
                    {
                        string json = await resp.Content.ReadAsStringAsync();

                        var rascunho = JObject.Parse(json);

                        //pegar horario do nascer do sol e do por do sol
                        DateTime time = new();
                        DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                        tempo = new()
                        {
                            lat = (double)rascunho["coord"]["lat"],
                            lon = (double)rascunho["coord"]["lon"],
                            description = (string)rascunho["weather"][0]["description"],
                            main = (string)rascunho["weather"][0]["main"],
                            temp_min = (double)rascunho["main"]["temp_min"],
                            temp_max = (double)rascunho["main"]["temp_max"],
                            speed = (double)rascunho["wind"]["speed"],
                            visibility = (int)rascunho["visibility"],
                            sunrise = sunrise.ToString(),
                            sunset = sunset.ToString(),
                        };

                     
                    }
                }
                
            }
            catch (HttpRequestException ex)
            {
                //erro de requisição na maioria das vezes acontece por falta de conexão
                await Application.Current.MainPage.DisplayAlert("Sem Conexão", "Por favor, verifique sua conexão com a internet e tente novamente.", "OK");
            }

            return tempo;
        }
    }
}
