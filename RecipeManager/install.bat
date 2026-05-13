@echo off
REM RecipeManager Installation Script for Windows
REM This script automates the setup process

echo.
echo ========================================
echo    Recipe Manager Installation Script
echo ========================================
echo.

REM Check if .NET is installed
echo [1/5] Checking for .NET SDK...
dotnet --version >nul 2>&1
if errorlevel 1 (
	echo ERROR: .NET SDK is not installed!
	echo Please install .NET 10 SDK from https://dotnet.microsoft.com/download
	pause
	exit /b 1
)
echo [OK] .NET SDK found
echo.

REM Navigate to project folder
echo [2/5] Navigating to project folder...
cd /d "%~dp0RecipeManager"
if errorlevel 1 (
	echo ERROR: Could not navigate to RecipeManager folder!
	pause
	exit /b 1
)
echo [OK] Project folder found
echo.

REM Restore NuGet packages
echo [3/5] Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
	echo ERROR: Failed to restore packages!
	pause
	exit /b 1
)
echo [OK] Packages restored
echo.

REM Create uploads directory if it doesn't exist
echo [4/5] Creating uploads folder...
if not exist "wwwroot\uploads" (
	mkdir wwwroot\uploads
	echo [OK] Uploads folder created
) else (
	echo [OK] Uploads folder already exists
)
echo.

REM Apply database migrations
echo [5/5] Initializing database...
dotnet ef database update
if errorlevel 1 (
	echo ERROR: Failed to update database!
	echo.
	echo Trying to install EF Core CLI tools...
	dotnet tool install --global dotnet-ef
	echo.
	echo Please run this script again.
	pause
	exit /b 1
)
echo [OK] Database initialized with seed data
echo.

echo.
echo ========================================
echo      Installation Complete! 
echo ========================================
echo.
echo To start the application, run:
echo   cd RecipeManager
echo   dotnet run
echo.
echo Then open in browser:
echo   https://localhost:5001
echo   or
echo   http://localhost:5000
echo.
pause
