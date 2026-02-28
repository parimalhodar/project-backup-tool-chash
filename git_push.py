import subprocess
import os

# ⭐ Project Identity
GIT_USER = "parimalhodar"
GIT_EMAIL = "parimal.court@gmail.com"

# ⭐ Repository URL
REPO_URL = "https://github.com/parimalhodar/project-backup-tool-chash.git"


def run(cmd):
    print(f">>> {cmd}")
    subprocess.run(cmd, shell=True)


def main():

    print("🚀 Smart Git Push Tool Starting...\n")

    # Check if .git exists
    if not os.path.exists(".git"):
        run("git init")

    # Set project level identity (important ⭐)
    run(f'git config user.name "{GIT_USER}"')
    run(f'git config user.email "{GIT_EMAIL}"')

    # Remove old remote if exists (prevents error)
    run("git remote remove origin 2>nul || true")

    # Add remote repo
    run(f"git remote add origin {REPO_URL}")

    # Git push flow
    run("git add .")

    commit_msg = input("Enter commit message: ")
    run(f'git commit -m "{commit_msg}"')

    run("git branch -M main")

    print("\n🚀 Pushing to GitHub...\n")
    run("git push -u origin main")

    print("\n✅ Push Completed Successfully!")


if __name__ == "__main__":
    main()