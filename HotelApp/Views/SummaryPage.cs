using System;

namespace HotelApp.Views
{
    // Removi o "partial" pois você não tem o arquivo XAML
    public class SummaryPage : ContentPage
    {
        public SummaryPage(string checkin, string checkout, string hospedes)
        {
            Title = "Resumo da Reserva";
            BackgroundColor = Color.FromArgb("#F5F4EF");

            // Criando a interface via C#
            var layout = new VerticalStackLayout
            {
                Padding = 30,
                Spacing = 20,
                Children = {
                    new Label { Text = "Sua Reserva", FontSize = 28, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#2D3A1F") },
                    new Frame {
                        BackgroundColor = Colors.White,
                        CornerRadius = 10,
                        Content = new VerticalStackLayout {
                            Spacing = 10,
                            Children = {
                                new Label { Text = $"📅 Check-in: {checkin}", TextColor = Colors.Black },
                                new Label { Text = $"📅 Check-out: {checkout}", TextColor = Colors.Black },
                                new Label { Text = $"👤 Hóspedes: {hospedes}", TextColor = Colors.Black }
                            }
                        }
                    },
                    new Button {
                        Text = "Confirmar",
                        BackgroundColor = Color.FromArgb("#6B7B4E"),
                        TextColor = Colors.White,
                        CornerRadius = 15,
                        HeightRequest = 55
                    }
                }
            };

            Content = new ScrollView { Content = layout };
        }
    }
}