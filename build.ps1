# build.ps1 - Complete build script for Project Backup Tool

Write-Host "=== Building Project Backup Tool ===" -ForegroundColor Cyan

# Clean
Write-Host "Cleaning..." -ForegroundColor Yellow
Remove-Item -Path "bin","obj","publish" -Recurse -Force -ErrorAction SilentlyContinue

# Restore
Write-Host "Restoring packages..." -ForegroundColor Yellow
dotnet restore

# Publish
Write-Host "Publishing single-file executable..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=embedded `
    -p:EnableCompressionInSingleFile=true `
    -o ./publish

# Check if publish succeeded
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    Write-Host "Executable: ./publish/ProjectBackupTool.exe" -ForegroundColor Green
    
    # Compile installer if InnoSetup is available
    $isccPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
    if (Test-Path $isccPath) {
        Write-Host "Compiling installer..." -ForegroundColor Yellow
        & $isccPath setup.iss
        Write-Host "✅ Installer created: ./installer/ProjectBackupTool_Setup_1.0.0.exe" -ForegroundColor Green
    }
} else {
    Write-Host "❌ Build failed!" -ForegroundColor Red
}

Write-Host "=== Build Complete ===" -ForegroundColor Cyan