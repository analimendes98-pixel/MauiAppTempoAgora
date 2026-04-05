using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System;
using System.Diagnostics;
// para net
using Microsoft.Maui.Networking;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked_Previsao(object sender, EventArgs e)
        {
            //  alerta sem net 
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await DisplayAlert("Sem Conexão", "Você precisa de internet para buscar a previsão.", "OK");
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        // parte 1: add Description, Speed e Visibility 

                        string dados_previsao = $"Descrição: {t.description} \n" +
                                                $"Vento: {t.speed} m/s \n" +
                                                $"Visibilidade: {t.visibility} m \n" +
                                                $"Temp Máx: {t.temp_max}°C \n" +
                                                $"Temp Min: {t.temp_min}°C \n" +
                                                $"Nascer do Sol: {t.sunrise} \n" +
                                                $"Por do Sol: {t.sunset}";

                        lbl_res.Text = dados_previsao;

                        string mapa = $"https://embed.windy.com/embed.html?" +
                                      $"type=map&location=coordinates&metricRain=mm&metricTemp=°C" +
                                      $"&metricWind=km/h&zoom=5&overlay=wind&product=ecmwf&level=surface" +
                                      $"&lat={t.lat.ToString().Replace(",", ".")}&lon={t.lon.ToString().Replace(",", ".")}";

                        wv_mapa.Source = mapa;
                    }
                    else
                    {
                        // parte: cidade não encontrada
                        lbl_res.Text = "Cidade não encontrada.";
                        await DisplayAlert("Busca", "Não encontramos a cidade digitada. Verifique o nome.", "OK");
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha o nome da cidade.";
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", "Erro ao buscar dados: " + ex.Message, "OK");
            }
        }

        private async void Button_Clicked_Localizacao(object sender, EventArgs e)
        {
            try
            {
                // Verifica internet também na localização por segurança
                if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Aviso", "Sem internet, o mapa não carregará.", "OK");
                }

                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)
                );

                Location? local = await Geolocation.Default.GetLocationAsync(request);

                if (local != null)
                {
                    lbl_coords.Text = $"Latitude: {local.Latitude} \n" +
                                      $"Longitude: {local.Longitude}";

                    GetCidade(local.Latitude, local.Longitude);
                }
                else
                {
                    lbl_coords.Text = "Nenhuma localização encontrada.";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro GPS", ex.Message, "OK");
            }
        }

        private async void GetCidade(double lat, double lon)
        {
            try
            {
                IEnumerable<Placemark> places = await Geocoding.Default.GetPlacemarksAsync(lat, lon);
                Placemark? place = places.FirstOrDefault();

                if (place != null)
                {
                    txt_cidade.Text = place.Locality;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Erro Geocoding: " + ex.Message);
            }
        }
    }
}