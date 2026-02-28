import subprocess
import os
from dotenv import load_dotenv

# Load .env file
load_dotenv()

GIT_USER = "parimalhodar"
GIT_EMAIL = "parimal.court@gmail.com"

# Read token from .env
TOKEN = os.getenv("GIT_TOKEN")

if TOKEN is None:
    print("❌ GIT_TOKEN not found in .env file")
    exit()

REPO_URL = f"https://{TOKEN}@github.com/parimalhodar/project-backup-tool-chash.git"


def run(cmd):
    print(f">>> {cmd}")
    subprocess.run(cmd, shell=True)


def main():

    print("🚀 FULL AUTO GIT PUSH STARTING...\n")

    run("git init")

    run(f'git config user.name "{GIT_USER}"')
    run(f'git config user.email "{GIT_EMAIL}"')

    run("git remote remove origin 2>nul || true")

    run(f"git remote add origin {REPO_URL}")

    run("git add .")

    msg = input("Enter commit message: ")
    run(f'git commit -m "{msg}"')

    run("git branch -M main")

    run("git push -u origin main")

    print("✅ PUSH SUCCESS!")


if __name__ == "__main__":
    main()