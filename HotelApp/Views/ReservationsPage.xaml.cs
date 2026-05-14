using System;

namespace HotelApp.Views
{
    public partial class ReservationsPage : ContentPage
    {
        public ReservationsPage()
        {
            InitializeComponent();
        }

        private async void OnCheckAvailabilityClicked(object sender, EventArgs e)
        {
            try
            {
                // Resolve CS0266: Garantimos que estamos pegando o valor DateTime
                DateTime dataEntrada = (DateTime)dtpCheckIn.Date;
                DateTime dataSaida = (DateTime)dtpCheckOut.Date;
                string hospedes = string.IsNullOrEmpty(HospedesEntry.Text) ? "1" : HospedesEntry.Text;

                if (dataSaida <= dataEntrada)
                {
                    await DisplayAlert("Erro", "A data de saída deve ser após a entrada.", "OK");
                    return;
                }

                // Navega para a página que você criou apenas no C#
                await Navigation.PushAsync(new SummaryPage(
                    dataEntrada.ToString("dd/MM/yyyy"),
                    dataSaida.ToString("dd/MM/yyyy"),
                    hospedes));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", "Erro ao navegar: " + ex.Message, "OK");
            }
        }
    }
}