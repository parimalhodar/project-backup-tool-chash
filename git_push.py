import subprocess

# ⭐ Your GitHub Repository URL
REPO_URL = "https://github.com/parimalhodar/project-backup-tool-chash.git"

def run(cmd):
    print(f">>> {cmd}")
    subprocess.run(cmd, shell=True, check=False)

def main():
    print("🚀 Git Auto Push Starting...\n")

    # Initialize git if needed
    run("git init")

    # Add remote (ignore error if already exists)
    run(f"git remote add origin {REPO_URL}")

    # Push steps
    run("git add .")

    msg = input("Enter commit message: ")
    run(f'git commit -m "{msg}"')

    run("git branch -M main")
    run("git push -u origin main")

    print("\n✅ Push Completed!")

if __name__ == "__main__":
    main()