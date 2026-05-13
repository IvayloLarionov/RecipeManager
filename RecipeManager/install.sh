#!/bin/bash

# RecipeManager Installation Script for Linux/Mac
# This script automates the setup process

echo ""
echo "========================================"
echo "  Recipe Manager Installation Script"
echo "========================================"
echo ""

# Check if .NET is installed
echo "[1/5] Checking for .NET SDK..."
if ! command -v dotnet &> /dev/null; then
	echo "ERROR: .NET SDK is not installed!"
	echo "Please install .NET 10 SDK from https://dotnet.microsoft.com/download"
	exit 1
fi
echo "[OK] .NET SDK found: $(dotnet --version)"
echo ""

# Navigate to project folder
echo "[2/5] Navigating to project folder..."
cd "$(dirname "$0")/RecipeManager" || {
	echo "ERROR: Could not navigate to RecipeManager folder!"
	exit 1
}
echo "[OK] Project folder found: $(pwd)"
echo ""

# Restore NuGet packages
echo "[3/5] Restoring NuGet packages..."
dotnet restore || {
	echo "ERROR: Failed to restore packages!"
	exit 1
}
echo "[OK] Packages restored"
echo ""

# Create uploads directory if it doesn't exist
echo "[4/5] Creating uploads folder..."
mkdir -p wwwroot/uploads
chmod 755 wwwroot/uploads
echo "[OK] Uploads folder created and permissions set"
echo ""

# Apply database migrations
echo "[5/5] Initializing database..."
dotnet ef database update || {
	echo "ERROR: Failed to update database!"
	echo ""
	echo "Trying to install EF Core CLI tools..."
	dotnet tool install --global dotnet-ef
	echo ""
	echo "Please run this script again."
	exit 1
}
echo "[OK] Database initialized with seed data"
echo ""

echo ""
echo "========================================"
echo "    Installation Complete! ✅"
echo "========================================"
echo ""
echo "To start the application, run:"
echo "  cd RecipeManager"
echo "  dotnet run"
echo ""
echo "Then open in browser:"
echo "  https://localhost:5001"
echo "  or"
echo "  http://localhost:5000"
echo ""
