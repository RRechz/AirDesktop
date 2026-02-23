using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AirDesktop.Views
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void NavView_Loaded(object sender, RoutedEventArgs e)
        {
            if (NavView.MenuItems.Count > 0)
            {
                NavView.SelectedItem = NavView.MenuItems[0];
            }
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
                return;
            }

            var selectedItem = (NavigationViewItem)args.SelectedItem;
            
            // BURASI DÜZELTİLDİ: string yerine string? yazarak null uyarısını sildik
            string? tag = selectedItem.Tag?.ToString();

            switch (tag)
            {
                case "Notes":
                    ContentFrame.Navigate(typeof(NotesPage));
                    break;
                case "Kai":
                    ContentFrame.Navigate(typeof(KaiPage));
                    break;
                case "Sync":
                    ContentFrame.Navigate(typeof(SyncPage));
                    break;
            }
        }
    }
}