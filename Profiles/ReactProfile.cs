using System.Collections.Generic;

namespace ProjectBackupTool.Profiles
{
    public class ReactProfile : LanguageProfile
    {
        public ReactProfile()
        {
            Name = "React/Web";
            Extensions = new HashSet<string> { ".js", ".jsx", ".ts", ".tsx", ".html", ".css", ".scss", ".sass", ".less", ".json", ".svg", ".md", ".txt" };
            IgnoreDirs = new HashSet<string> { "node_modules", "build", "dist", "public", ".next", ".docusaurus", "coverage", ".git", ".vscode", ".idea" };
            IgnoreFiles = new HashSet<string> { "yarn.lock", "package-lock.json", "pnpm-lock.yaml", ".DS_Store", "Thumbs.db", "*.log" };
        }
    }
}