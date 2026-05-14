using Microsoft.Maui.Controls;

namespace HotelApp.Views
{
    public partial class InfoPage : ContentPage
    {
        public InfoPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Método que alterna a visibilidade das informações.
        /// </summary>
        private void OnToggleInfo(object sender, EventArgs e)
        {
            // 1. Identificamos qual Frame foi clicado
            if (sender is Frame frame && frame.GestureRecognizers.Count > 0)
            {
                var gesture = (TapGestureRecognizer)frame.GestureRecognizers[0];
                string parameter = gesture.CommandParameter?.ToString();

                // 2. Buscamos o Label correspondente pelo nome (x:Name) definido no XAML
                // O nome esperado é "Label" + o parâmetro (ex: LabelSobre)
                Label targetLabel = this.FindByName<Label>($"Label{parameter}");

                if (targetLabel != null)
                {
                    // 3. Inverte o estado de visibilidade (se true vira false, se false vira true)
                    targetLabel.IsVisible = !targetLabel.IsVisible;

                    // Opcional: Pequena animação de opacidade para ficar mais elegante
                    if (targetLabel.IsVisible)
                    {
                        targetLabel.Opacity = 0;
                        targetLabel.FadeTo(1, 250); // Leva 250ms para aparecer
                    }
                }
            }
        }
    }
}