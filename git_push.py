import subprocess
import os
from dotenv import load_dotenv

# =============================
# CONFIGURATION
# =============================

GIT_USER = "parimalhodar"
GIT_EMAIL = "parimal.court@gmail.com"

REPO_URL_BASE = "github.com/parimalhodar/project-backup-tool-chash.git"

# Load environment variables
load_dotenv()

TOKEN = os.getenv("GIT_TOKEN")

if TOKEN is None:
    print("❌ ERROR: GIT_TOKEN not found in .env file")
    print("Add GIT_TOKEN=ghp_xxxxx in .env")
    exit()

REPO_URL = f"https://{TOKEN}@{REPO_URL_BASE}"


# =============================
# RUN COMMAND FUNCTION
# =============================

def run(cmd):
    print(f">>> {cmd}")
    subprocess.run(cmd, shell=True)


# =============================
# MAIN LOGIC
# =============================

def main():

    print("🚀 FULL AUTO GIT BACKUP PUSH STARTING...\n")

    # Initialize git repo if not exists
    if not os.path.exists(".git"):
        run("git init")

    # Set project identity
    run(f'git config user.name "{GIT_USER}"')
    run(f'git config user.email "{GIT_EMAIL}"')

    # Remove old remote safely
    run("git remote remove origin 2>nul || true")

    # Add remote repo
    run(f"git remote add origin {REPO_URL}")

    # Git operations
    run("git add .")

    msg = input("Enter commit message: ")
    run(f'git commit -m "{msg}"')

    run("git branch -M main")

    print("\n🚀 Pushing to GitHub...\n")

    run("git push -u origin main")

    print("\n✅ SUCCESSFULLY PUSHED TO GITHUB!")


# =============================
# START PROGRAM
# =============================

if __name__ == "__main__":
    main()