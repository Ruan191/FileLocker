
using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Core.Primitives;
using CommunityToolkit.Maui.Storage;
using FileLocker.Core.Models;
using Microsoft.Maui.Storage;

namespace File_Locker.Views
{
    public partial class MainPage : ContentPage
    {
        public bool SettingsVisible { get; set; } = false;
        public ObservableCollection<FolderItem> Folders { get; set; }
        private readonly IFolderPicker _folderPicker;
        private FolderItem _selectedFolderSettings;

        public MainPage(IFolderPicker folderPicker)
        {
            InitializeComponent();
            Folders = new ObservableCollection<FolderItem>
            {
                new FolderItem { Name = "Documents", IsVisibilityLocked = true, IsEncrypted = false },
                new FolderItem { Name = "Photos", IsVisibilityLocked = false, IsEncrypted = true },
                new FolderItem { Name = "Videos", IsVisibilityLocked = true, IsEncrypted = true }
            };

            _folderPicker = folderPicker;
            BindingContext = this;
            FolderBtn.Command = new Command(async () => await OnAddFolderClicked());
        }

        private void OnFolderTapped(object sender, EventArgs e)
        {
            if (sender is Border frame && frame.BindingContext is FolderItem folder)
            {
                // Handle click
                DisplayAlert("Clicked", $"You clicked {folder.Name}", "OK");
            }
        }

        private void OnSettingsButtonClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.BindingContext is FolderItem folder)
            {
                SettingsVisible = true;
                OnPropertyChanged(nameof(SettingsVisible));
                HideCheckBox.IsChecked = folder.IsVisibilityLocked;
                EncryptCheckBox.IsChecked = folder.IsEncrypted;
                _selectedFolderSettings = folder;
            }
        }

        private void HideCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            HideCheckBox.IsChecked = e.Value;
        }           

        private void EncryptCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            EncryptCheckBox.IsChecked = e.Value;
        }

        private async void OnGoToFilesPageClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(FilesPage));
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (_selectedFolderSettings is null)
                return;

            _selectedFolderSettings.IsVisibilityLocked = HideCheckBox.IsChecked;
            _selectedFolderSettings.IsEncrypted = EncryptCheckBox.IsChecked;

            SettingsVisible = false;
            OnPropertyChanged(nameof(SettingsVisible));

            await DisplayAlert("Saved", $"Settings for {_selectedFolderSettings.Name} saved!", "OK");
        }

        private async Task OnAddFolderClicked()
        {
            var result = await _folderPicker.PickAsync();
            var newFolderItem = new FolderItem() { Name = result.Folder.Name, IsVisibilityLocked = false, IsEncrypted = false };
            Folders.Add(newFolderItem);
            DisplayAlert("Clicked", $"You clicked {result.Folder.Name}", "OK");
        }
    }
}
