import subprocess

# ⭐ Project Git Identity (Only This Project)
GIT_USER = "parimalhodar"
GIT_EMAIL = "parimal.court@gmail.com"

# ⭐ Your Repository URL (HTTPS recommended for you)
REPO_URL = "https://github.com/parimalhodar/project-backup-tool-chash.git"


def run(cmd):
    print(f">>> {cmd}")
    subprocess.run(cmd, shell=True)


def main():

    print("🚀 Smart Git Push Starting...\n")

    # Initialize git if needed
    run("git init")

    # Set project level identity (IMPORTANT ⭐)
    run(f'git config user.name "{GIT_USER}"')
    run(f'git config user.email "{GIT_EMAIL}"')

    # Set remote repo
    run("git remote remove origin")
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