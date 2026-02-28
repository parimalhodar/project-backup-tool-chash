using System.Collections.Generic;

namespace ProjectBackupTool.Profiles
{
    public class CSharpProfile : LanguageProfile
    {
        public CSharpProfile()
        {
            Name = "C#";
            Extensions = new HashSet<string> { ".cs", ".xaml", ".csproj", ".sln", ".json", ".xml", ".config", ".resx", ".cshtml", ".razor", ".md", ".txt" };
            IgnoreDirs = new HashSet<string> { "bin", "obj", ".vs", ".vscode", ".idea", "packages", "Debug", "Release", "x64", "x86", "TestResults", ".git" };
            IgnoreFiles = new HashSet<string> { "*.suo", "*.user", "*.pdb", "*.cache", "*.dll", "*.exe", "Thumbs.db" };
        }
    }
}