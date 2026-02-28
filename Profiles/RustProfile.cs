using System.Collections.Generic;

namespace ProjectBackupTool.Profiles
{
    public class RustProfile : LanguageProfile
    {
        public RustProfile()
        {
            Name = "Rust";
            Extensions = new HashSet<string> { ".rs", ".toml", ".lock", ".md", ".txt" };
            IgnoreDirs = new HashSet<string> { "target", ".git", ".vscode", ".idea" };
            IgnoreFiles = new HashSet<string> { "*.rlib", "*.so", "*.dll", "*.exe", "*.pdb", ".DS_Store" };
        }
    }
}