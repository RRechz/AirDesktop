using System;
using System.Text.Json.Serialization;
using Microsoft.UI.Xaml;

namespace AirDesktop.Models
{
    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty; 
        public string Text { get; set; } = string.Empty;
        public string Time { get; set; } = DateTime.Now.ToString("HH:mm");
        
        // YENİ: Yapay zeka yanıt bekliyor mu?
        public bool IsLoading { get; set; } = false;

        [JsonIgnore] 
        public bool IsKai => Role == "Kai";
        
        [JsonIgnore]
        public HorizontalAlignment Alignment => IsKai ? HorizontalAlignment.Left : HorizontalAlignment.Right;
        
        [JsonIgnore]
        public Microsoft.UI.Xaml.Media.Brush BackgroundBrush => IsKai ? 
            (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["CardBackgroundFillColorDefaultBrush"] : 
            (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["AccentFillColorDefaultBrush"];
        
        [JsonIgnore]
        public Microsoft.UI.Xaml.Media.Brush TextBrush => IsKai ? 
            (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorPrimaryBrush"] : 
            new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);

        // YENİ: XAML'da Converter kullanmadan göster/gizle yapmak için
        [JsonIgnore]
        public Visibility LoadingVisibility => IsLoading ? Visibility.Visible : Visibility.Collapsed;
        
        [JsonIgnore]
        public Visibility TextVisibility => IsLoading ? Visibility.Collapsed : Visibility.Visible;
    }
}