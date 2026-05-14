using System;
using Microsoft.Maui.Controls;

namespace HotelApp.Views
{
    public partial class ServicesPage : ContentPage
    {
        public ServicesPage()
        {
            InitializeComponent();
        }

        private void OnFilterClicked(object sender, EventArgs e)
        {
            // O try protege todo o bloco de lógica
            try
            {
                // 1. Validamos se o botão e o parâmetro existem
                if (sender is Button button && button.CommandParameter != null)
                {
                    string filtro = button.CommandParameter.ToString();

                    // 2. Escondemos todos os grupos (os x:Name do XAML)
                    // Se o XAML não tiver x:Name="GroupGastronomia", o try pula para o catch
                    GroupGastronomia.IsVisible = false;
                    GroupLazer.IsVisible = false;
                    GroupBemEstar.IsVisible = false;

                    // 3. Mostramos apenas o desejado
                    switch (filtro)
                    {
                        case "Gastronomia":
                            GroupGastronomia.IsVisible = true;
                            break;
                        case "Lazer":
                            GroupLazer.IsVisible = true;
                            break;
                        case "Bem-estar":
                            GroupBemEstar.IsVisible = true;
                            break;
                        case "Todos":
                            GroupGastronomia.IsVisible = true;
                            GroupLazer.IsVisible = true;
                            GroupBemEstar.IsVisible = true;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Se der qualquer erro (como um nome errado), o app avisa aqui
                System.Diagnostics.Debug.WriteLine($"ERRO NO FILTRO: {ex.Message}");

                // Opcional: Mostrar um alerta na tela para você saber que falhou
                // DisplayAlert("Erro", "Falha ao filtrar os serviços.", "OK");
            }
        }
    }
}