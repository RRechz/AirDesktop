using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using AirDesktop.Views;

namespace AirDesktop
{
    public partial class App : Application
    {
        private Window window = Window.Current;

        // Uygulamanın Beyni
        public static ViewModels.MainViewModel GlobalViewModel { get; set; } = new();

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            window ??= new Window();
            window.Title = "AirDesktop - Babel Software";
            window.SystemBackdrop = new Microsoft.UI.Xaml.Media.MicaBackdrop();

            if (window.Content is not Frame rootFrame)
            {
                rootFrame = new Frame();
                rootFrame.NavigationFailed += OnNavigationFailed;
                window.Content = rootFrame;
            }

            _ = rootFrame.Navigate(typeof(MainPage), e.Arguments);
            window.Activate();
        }

        void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
        }
    }
}