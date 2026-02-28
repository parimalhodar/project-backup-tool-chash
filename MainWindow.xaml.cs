using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel; // For INotifyPropertyChanged
using System.Runtime.CompilerServices;
using System.Windows.Media; // For Colors
using ProjectBackupTool.Models;
using ProjectBackupTool.Profiles;
using ProjectBackupTool.Services;

namespace ProjectBackupTool
{
    public partial class MainWindow : Window
    {
        private FileScanner _scanner;
        private string? _selectedPath;

        // Main Data for Tree
        public ObservableCollection<FileNode> TreeItems { get; set; } = new ObservableCollection<FileNode>();

        // Main Data for Extension List
        public ObservableCollection<ExtensionItem> ExtensionList { get; set; } = new ObservableCollection<ExtensionItem>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            _scanner = new FileScanner();
            _scanner.ProgressChanged += Scanner_ProgressChanged;
        }

        private void SelectFolder_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.UseDescriptionForTitle = true;
                dialog.Description = "Select Project Root Folder";

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _selectedPath = dialog.SelectedPath;
                    lblCurrentFolder.Content = $"📂 Project: {Path.GetFileName(_selectedPath)}";
                    RefreshTree();
                }
            }
        }

        private void CmbProfile_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_selectedPath))
                RefreshTree();
        }

        private async void RefreshTree()
        {
            TreeItems.Clear();
            ExtensionList.Clear(); // Clear old stats
            txtStatus.Text = "Scanning...";
            pbStatus.IsIndeterminate = true;
            cmbProfile.IsEnabled = false;

            string typeTag = ((System.Windows.Controls.ComboBoxItem)cmbProfile.SelectedItem).Tag.ToString() ?? "ALL";
            LanguageProfile? profile = null;

            switch (typeTag)
            {
                case "CS": profile = new CSharpProfile(); break;
                case "PY": profile = new PythonProfile(); break;
                case "REACT": profile = new ReactProfile(); break;
                case "RUST": profile = new RustProfile(); break;
                default: profile = null; break;
            }

            var nodes = await _scanner.ScanDirectoryAsync(_selectedPath!, profile);

            foreach (var node in nodes)
            {
                node.IsExpanded = true;
                TreeItems.Add(node);
            }

            pbStatus.IsIndeterminate = false;
            pbStatus.Value = 100;
            txtStatus.Text = "Done";
            cmbProfile.IsEnabled = true;

            CalculateStats();
        }

        private void Scanner_ProgressChanged(int current, int total)
        {
            Dispatcher.Invoke(() =>
            {
                pbStatus.Maximum = total;
                pbStatus.Value = current;
                txtStatus.Text = $"Processing {current}/{total}";
            });
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e) => CalculateStats();

        // --- BUTTONS ---
        private void ExpandAll_Click(object sender, RoutedEventArgs e) => SetExpansionRecursive(TreeItems, true);
        private void CollapseAll_Click(object sender, RoutedEventArgs e) => SetExpansionRecursive(TreeItems, false);
        private void SelectAll_Click(object sender, RoutedEventArgs e) { SetSelectionRecursive(TreeItems, true); CalculateStats(); }
        private void UnselectAll_Click(object sender, RoutedEventArgs e) { SetSelectionRecursive(TreeItems, false); CalculateStats(); }

        private void SetExpansionRecursive(ObservableCollection<FileNode> nodes, bool isExpanded)
        {
            foreach (var node in nodes)
            {
                node.IsExpanded = isExpanded;
                if (node.Children.Count > 0) SetExpansionRecursive(node.Children, isExpanded);
            }
        }

        private void SetSelectionRecursive(ObservableCollection<FileNode> nodes, bool isChecked)
        {
            foreach (var node in nodes)
            {
                node.IsChecked = isChecked;
                if (node.Children.Count > 0) SetSelectionRecursive(node.Children, isChecked);
            }
        }

        // --- UPDATED LOGIC: Extension Click ---
        private void LstExtensions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstExtensions.SelectedItem is ExtensionItem selectedItem)
            {
                string ext = selectedItem.Name;

                // Toggle Logic:
                // If currently "Selected" (Green/Blue) -> Uncheck all
                // If currently "Unselected" (Gray) -> Check all
                bool newState = !selectedItem.IsSelected;

                ToggleExtensionRecursive(TreeItems, ext, newState);
                CalculateStats();

                // Clear selection so user can click again
                lstExtensions.SelectedItem = null;
            }
        }

        private void ToggleExtensionRecursive(ObservableCollection<FileNode> nodes, string targetExt, bool state)
        {
            foreach (var node in nodes)
            {
                if (!node.IsDirectory)
                {
                    string nodeExt = string.IsNullOrEmpty(node.Extension) ? "[no ext]" : node.Extension;
                    if (nodeExt == targetExt)
                    {
                        node.IsChecked = state;
                    }
                }
                if (node.Children.Count > 0) ToggleExtensionRecursive(node.Children, targetExt, state);
            }
        }

        // --- UPDATED LOGIC: Stats Calculation ---
        private void CalculateStats()
        {
            long totalLines = 0;
            int fileCount = 0;

            // Dictionary to track stats per extension
            // Key: Extension, Value: ExtensionItem (ViewModel)
            var statsMap = new Dictionary<string, ExtensionItem>();

            // 1. Gather Data from Tree
            void Recurse(ObservableCollection<FileNode> nodes)
            {
                foreach (var n in nodes)
                {
                    if (!n.IsDirectory)
                    {
                        string ext = string.IsNullOrEmpty(n.Extension) ? "[no ext]" : n.Extension;

                        if (!statsMap.ContainsKey(ext))
                            statsMap[ext] = new ExtensionItem { Name = ext, TotalFiles = 0, SelectedFiles = 0, TotalLines = 0 };

                        statsMap[ext].TotalFiles++;
                        statsMap[ext].TotalLines += n.LineCount; // Total lines in project

                        if (n.IsChecked)
                        {
                            totalLines += n.LineCount;
                            fileCount++;
                            statsMap[ext].SelectedFiles++;
                        }
                    }
                    Recurse(n.Children);
                }
            }

            Recurse(TreeItems);

            // 2. Update Global Stats Labels
            txtTotalLines.Text = $"{totalLines:N0}";
            txtTotalFiles.Text = $"{fileCount:N0}";

            // 3. Update Extension List (Smart Refresh)
            // We rebuild the list to ensure sorting, but map the data correctly
            var sortedStats = statsMap.Values.OrderByDescending(x => x.TotalLines).ToList();

            ExtensionList.Clear();
            foreach (var item in sortedStats)
            {
                // Determine visual state
                if (item.SelectedFiles == 0)
                {
                    item.StatusColor = Brushes.Gray;
                    item.IsSelected = false;
                }
                else if (item.SelectedFiles == item.TotalFiles)
                {
                    item.StatusColor = Brushes.ForestGreen; // All selected
                    item.IsSelected = true;
                }
                else
                {
                    item.StatusColor = Brushes.RoyalBlue; // Partial
                    item.IsSelected = true;
                }

                ExtensionList.Add(item);
            }
        }

        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            if (TreeItems.Count == 0) return;

            var saveDialog = new SaveFileDialog
            {
                Filter = "Text Files|*.txt",
                FileName = $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (saveDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"PROJECT BACKUP: {_selectedPath}");
                sb.AppendLine($"DATE: {DateTime.Now}");
                sb.AppendLine($"FILES: {txtTotalFiles.Text}");
                sb.AppendLine("==================================================\n");

                void RecurseWrite(ObservableCollection<FileNode> nodes)
                {
                    foreach (var n in nodes)
                    {
                        if (n.IsChecked)
                        {
                            if (!n.IsDirectory)
                            {
                                string relPath = Path.GetRelativePath(_selectedPath!, n.FullPath);
                                sb.AppendLine($"==================================================");
                                sb.AppendLine($"FILE: {relPath}");
                                sb.AppendLine($"==================================================");
                                try { sb.AppendLine(File.ReadAllText(n.FullPath)); }
                                catch (Exception ex) { sb.AppendLine($"[Error reading file: {ex.Message}]"); }
                                sb.AppendLine("\n");
                            }
                            RecurseWrite(n.Children);
                        }
                    }
                }

                RecurseWrite(TreeItems);
                File.WriteAllText(saveDialog.FileName, sb.ToString());
                System.Windows.MessageBox.Show($"Backup successfully saved to:\n{saveDialog.FileName}", "Success");
            }
        }
    }

    // --- VIEW MODEL FOR EXTENSION LIST ---
    public class ExtensionItem : INotifyPropertyChanged
    {
        public string Name { get; set; } = string.Empty;
        public int TotalFiles { get; set; }
        public int SelectedFiles { get; set; }
        public long TotalLines { get; set; }

        // Helper to track logic state
        public bool IsSelected { get; set; }

        // UI Properties
        private SolidColorBrush _statusColor = Brushes.Gray;
        public SolidColorBrush StatusColor
        {
            get => _statusColor;
            set { _statusColor = value; OnPropertyChanged(); }
        }

        public string DisplayText => $"{Name} ({SelectedFiles}/{TotalFiles})";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}