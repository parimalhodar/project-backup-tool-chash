using System.Collections.Generic;

namespace ProjectBackupTool.Profiles
{
    public class PythonProfile : LanguageProfile
    {
        public PythonProfile()
        {
            Name = "Python";
            Extensions = new HashSet<string> { ".py", ".pyw", ".pyi", ".ini", ".cfg", ".toml", ".yaml", ".yml", ".json", ".md", ".txt", ".ipynb" };
            IgnoreDirs = new HashSet<string> { "__pycache__", "venv", ".venv", "env", ".env", "dist", "build", ".pytest_cache", ".mypy_cache", ".tox", ".git", ".idea", ".vscode" };
            IgnoreFiles = new HashSet<string> { "*.pyc", "*.pyo", "*.pyd", ".coverage", ".DS_Store" };
        }
    }
}