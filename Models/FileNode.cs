using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;

namespace ProjectBackupTool.Models
{
    public class FileNode : INotifyPropertyChanged
    {
        private bool _isChecked = true;
        private bool _isExpanded = false; // New Property
        private long _lineCount;
        private string _displayText = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public bool IsDirectory { get; set; }
        public string Extension { get; set; } = string.Empty;
        public ObservableCollection<FileNode> Children { get; set; } = new ObservableCollection<FileNode>();

        public string DisplayText
        {
            get => IsDirectory ? Name : $"{Name} ({_lineCount:N0} lines)";
            set { _displayText = value; OnPropertyChanged(); }
        }

        public long LineCount
        {
            get => _lineCount;
            set
            {
                _lineCount = value;
                DisplayText = IsDirectory ? Name : $"{Name} ({_lineCount:N0} lines)";
                OnPropertyChanged();
            }
        }

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged();
                }
            }
        }

        // New Property for Expand/Collapse functionality
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class InverseBooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (Visibility)value == Visibility.Collapsed;
        }
    }
}