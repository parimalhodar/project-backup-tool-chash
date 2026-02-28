using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ProjectBackupTool.Models;
using ProjectBackupTool.Profiles;

namespace ProjectBackupTool.Services
{
    public class FileScanner
    {
        private HashSet<string> _globalIgnoreDirs;

        public event Action<int, int>? ProgressChanged; // Current, Total

        public FileScanner()
        {
            // Gather all ignore directories from all profiles to prevent deep scanning useless folders
            var profiles = new List<LanguageProfile> {
                new CSharpProfile(), new PythonProfile(), new ReactProfile(), new RustProfile()
            };

            _globalIgnoreDirs = new HashSet<string>();
            foreach (var p in profiles)
                foreach (var d in p.IgnoreDirs) _globalIgnoreDirs.Add(d);
        }

        public async Task<ObservableCollection<FileNode>> ScanDirectoryAsync(string rootPath, LanguageProfile? activeProfile)
        {
            return await Task.Run(() =>
            {
                var rootNodes = new ObservableCollection<FileNode>();
                if (!Directory.Exists(rootPath)) return rootNodes;

                // 1. Recursive Scan
                var rootNode = RecursiveScan(new DirectoryInfo(rootPath), activeProfile);

                // 2. Collect all file nodes for flat processing
                var allFiles = GetAllFileNodes(rootNode);
                int totalFiles = allFiles.Count;
                int processed = 0;

                // 3. Count Lines (Parallel for speed)
                Parallel.ForEach(allFiles, fileNode =>
                {
                    try
                    {
                        fileNode.LineCount = File.ReadLines(fileNode.FullPath).Count();
                    }
                    catch { fileNode.LineCount = 0; }

                    System.Threading.Interlocked.Increment(ref processed);

                    // Update progress every 10 files to avoid UI flooding
                    if (processed % 10 == 0) ProgressChanged?.Invoke(processed, totalFiles);
                });

                ProgressChanged?.Invoke(totalFiles, totalFiles);

                // Add children of the logical root to the tree collection
                foreach (var child in rootNode.Children)
                    rootNodes.Add(child);

                return rootNodes;
            });
        }

        private FileNode RecursiveScan(DirectoryInfo dir, LanguageProfile? profile)
        {
            var node = new FileNode
            {
                Name = dir.Name,
                FullPath = dir.FullName,
                IsDirectory = true
            };

            try
            {
                foreach (var directory in dir.GetDirectories())
                {
                    if (_globalIgnoreDirs.Contains(directory.Name)) continue;
                    var childDir = RecursiveScan(directory, profile);
                    if (childDir.Children.Count > 0) node.Children.Add(childDir);
                }

                foreach (var file in dir.GetFiles())
                {
                    string ext = file.Extension.ToLower();

                    // Filter Logic: If a profile is active, strictly check extensions
                    if (profile != null && !profile.Extensions.Contains(ext)) continue;

                    // Also check for ignored files (like .DS_Store)
                    bool isIgnored = false;
                    if (profile != null)
                    {
                        foreach (var ignorePattern in profile.IgnoreFiles)
                        {
                            // Simple wildcard match for *.ext
                            if (ignorePattern.StartsWith("*") && file.Name.EndsWith(ignorePattern.Substring(1))) isIgnored = true;
                            else if (file.Name == ignorePattern) isIgnored = true;
                        }
                    }
                    if (isIgnored) continue;

                    node.Children.Add(new FileNode
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        Extension = ext,
                        IsChecked = true
                    });
                }
            }
            catch (UnauthorizedAccessException) { /* Skip system folders */ }

            return node;
        }

        private List<FileNode> GetAllFileNodes(FileNode parent)
        {
            var list = new List<FileNode>();
            foreach (var child in parent.Children)
            {
                if (!child.IsDirectory) list.Add(child);
                else list.AddRange(GetAllFileNodes(child));
            }
            return list;
        }
    }
}