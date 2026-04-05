# Student Management System - Automated Setup Script
# Run this script to automatically set up the project

Write-Host "🚀 Student Management System - Setup Script" -ForegroundColor Cyan
Write-Host "===========================================" -ForegroundColor Cyan

# Check .NET installation
Write-Host "`n1️⃣  Checking .NET installation..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ .NET SDK installed: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "❌ .NET SDK not found. Please install from: https://dotnet.microsoft.com/download/dotnet/10.0" -ForegroundColor Red
    exit 1
}

# Install EF Core CLI tool
Write-Host "`n2️⃣  Installing Entity Framework Core CLI tool..." -ForegroundColor Yellow
dotnet tool install --global dotnet-ef
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ EF Core CLI installed successfully" -ForegroundColor Green
} else {
    Write-Host "⚠️  EF Core CLI might already be installed. Updating..." -ForegroundColor Yellow
    dotnet tool update --global dotnet-ef
}

# Verify EF Core installation
Write-Host "`n3️⃣  Verifying EF Core CLI..." -ForegroundColor Yellow
$efVersion = dotnet ef --version
Write-Host "✅ EF Core version: $efVersion" -ForegroundColor Green

# Restore NuGet packages
Write-Host "`n4️⃣  Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ NuGet packages restored" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to restore packages" -ForegroundColor Red
    exit 1
}

# Create database
Write-Host "`n5️⃣  Creating database and running migrations..." -ForegroundColor Yellow
dotnet ef database update
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Database created and migrations applied" -ForegroundColor Green
} else {
    Write-Host "❌ Failed to create database" -ForegroundColor Red
    exit 1
}

# Build project
Write-Host "`n6️⃣  Building project..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Project built successfully" -ForegroundColor Green
} else {
    Write-Host "❌ Build failed" -ForegroundColor Red
    exit 1
}

Write-Host "`n✅ Setup completed successfully!" -ForegroundColor Green
Write-Host "===========================================" -ForegroundColor Cyan
Write-Host "`n🚀 To start the application, run:" -ForegroundColor Cyan
Write-Host "   dotnet run" -ForegroundColor White
Write-Host "`n📖 Then open Swagger UI at:" -ForegroundColor Cyan
Write-Host "   https://localhost:7000/" -ForegroundColor White
Write-Host "`n📚 For documentation, see:" -ForegroundColor Cyan
Write-Host "   - README.md" -ForegroundColor White
Write-Host "   - QUICKSTART.md" -ForegroundColor White
Write-Host "   - TROUBLESHOOTING.md" -ForegroundColor White
Write-Host "===========================================" -ForegroundColor Cyan
