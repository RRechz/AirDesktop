using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;

namespace AirDesktop.Views
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            this.InitializeComponent();
            this.DataContext = App.GlobalViewModel; // Beyni sayfaya bağlıyoruz
        }

        // Kaydet butonuna basıldığında çalışacak kod
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // MainViewModel içindeki kaydetme fonksiyonunu tetikliyoruz
            App.GlobalViewModel.SaveSettings();
            
            // Kullanıcıya şık bir geri bildirim veriyoruz
            SaveButton.Content = "✓ Başarıyla Kaydedildi";
            await Task.Delay(2000); // 2 saniye bekle
            SaveButton.Content = "Ayarları Kaydet"; // Butonu eski haline çevir
        }
    }
}