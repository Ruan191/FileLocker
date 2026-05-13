using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FileLocker.Core.Models
{
    public class FolderItem : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private bool _isVisibilityLocked;
        private bool _isEncrypted;

        public required string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public bool IsVisibilityLocked
        {
            get => _isVisibilityLocked;
            set
            {
                if (_isVisibilityLocked != value)
                {
                    _isVisibilityLocked = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsEncrypted
        {
            get => _isEncrypted;
            set
            {
                if (_isEncrypted != value)
                {
                    _isEncrypted = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
