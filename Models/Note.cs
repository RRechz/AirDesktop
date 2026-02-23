using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AirDesktop.Models
{
    // YENİ: Note sınıfımız artık ObservableObject miras alıyor
    public partial class Note : ObservableObject
    {
        [ObservableProperty]
        private string _id = Guid.NewGuid().ToString();

        [ObservableProperty]
        private string _title = string.Empty;

        [ObservableProperty]
        private string _content = string.Empty;

        [ObservableProperty]
        private DateTime _lastModified = DateTime.Now;

        [ObservableProperty]
        private bool _isSynced = false;
    // Mevcut Title, Content, LastModified özelliklerinin altına şunu ekle:
        private string _folderName = "Tüm Notlar";
        public string FolderName
        {
            get => _folderName;
            set => SetProperty(ref _folderName, value);
        }
    }
}