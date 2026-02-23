using Microsoft.UI.Xaml.Controls;

namespace AirDesktop.Views
{
    public sealed partial class SyncPage : Page
    {
        public SyncPage()
        {
            this.InitializeComponent();
            
            // Tüm o değişkenlerin çalışması için arayüzü ana beyne (ViewModel) bağlıyoruz
            this.DataContext = App.GlobalViewModel; 
        }
    }
}