using System;
using Microsoft.Maui.Controls;

namespace HotelApp.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        // Este método precisa de ser 'private' ou 'public' e 'async' para a navegação
        private async void OnServicesButtonClicked(object sender, EventArgs e)
        {
            try
            {
                // Mostra um log no console para sabermos que o clique funcionou
                System.Diagnostics.Debug.WriteLine("Botão clicado! Tentando navegar...");

                // Tenta abrir a página de serviços
                // IMPORTANTE: A classe 'ServicesPage' deve existir no teu projeto
                await Navigation.PushAsync(new ServicesPage());
            }
            catch (Exception ex)
            {
                // Se der erro (ex: ServicesPage não existe), avisa o utilizador
                await DisplayAlert("Erro", "Não foi possível carregar a página de serviços.", "OK");

                // Imprime o erro real no console para tu leres enquanto programas
                System.Diagnostics.Debug.WriteLine($"ERRO DE NAVEGAÇÃO: {ex.Message}");
            }
        }
    }
}