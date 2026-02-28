using System.Collections.Generic;

namespace ProjectBackupTool.Profiles
{
    public abstract class LanguageProfile
    {
        public string Name { get; set; } = "Unknown";
        public HashSet<string> Extensions { get; set; } = new HashSet<string>();
        public HashSet<string> IgnoreDirs { get; set; } = new HashSet<string>();
        public HashSet<string> IgnoreFiles { get; set; } = new HashSet<string>();
    }
}