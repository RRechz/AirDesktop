using Microsoft.UI.Xaml.Controls;

namespace AirDesktop.Views
{
    public sealed partial class KaiPage : Page
    {
        public KaiPage()
        {
            this.InitializeComponent();
            this.DataContext = App.GlobalViewModel; // Beyni bağla
        }
    }
}