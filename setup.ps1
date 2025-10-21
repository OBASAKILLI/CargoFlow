# CargoFlow Setup Script for MySQL
# This script will set up the database and run the application

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  CargoFlow Setup Script (MySQL)" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET 8 is installed
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ .NET SDK $dotnetVersion found" -ForegroundColor Green
} else {
    Write-Host "✗ .NET SDK not found. Please install .NET 8 SDK" -ForegroundColor Red
    exit 1
}

# Check if MySQL is accessible
Write-Host ""
Write-Host "Checking MySQL connection..." -ForegroundColor Yellow
$mysqlTest = mysql -u root -pkili100000 -e "SELECT 1;" 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ MySQL connection successful" -ForegroundColor Green
} else {
    Write-Host "✗ MySQL connection failed. Please ensure MySQL is running and password is correct" -ForegroundColor Red
    Write-Host "  Connection details: Server=localhost, User=root, Password=kili100000" -ForegroundColor Yellow
    exit 1
}

# Restore NuGet packages
Write-Host ""
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Packages restored successfully" -ForegroundColor Green
} else {
    Write-Host "✗ Failed to restore packages" -ForegroundColor Red
    exit 1
}

# Check if EF Core tools are installed
Write-Host ""
Write-Host "Checking EF Core tools..." -ForegroundColor Yellow
$efVersion = dotnet ef --version 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ EF Core tools found: $efVersion" -ForegroundColor Green
} else {
    Write-Host "Installing EF Core tools..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ EF Core tools installed" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to install EF Core tools" -ForegroundColor Red
        exit 1
    }
}

# Ask if user wants to reset database
Write-Host ""
$reset = Read-Host "Do you want to reset the database? (y/N)"
if ($reset -eq "y" -or $reset -eq "Y") {
    Write-Host "Dropping existing database..." -ForegroundColor Yellow
    dotnet ef database drop --force
    
    Write-Host "Removing existing migrations..." -ForegroundColor Yellow
    if (Test-Path "Migrations") {
        Remove-Item -Path "Migrations" -Recurse -Force
        Write-Host "✓ Migrations removed" -ForegroundColor Green
    }
}

# Create migration if it doesn't exist
Write-Host ""
if (-not (Test-Path "Migrations")) {
    Write-Host "Creating database migration..." -ForegroundColor Yellow
    dotnet ef migrations add InitialCreate
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Migration created successfully" -ForegroundColor Green
    } else {
        Write-Host "✗ Failed to create migration" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "✓ Migrations already exist" -ForegroundColor Green
}

# Apply migrations
Write-Host ""
Write-Host "Applying migrations to database..." -ForegroundColor Yellow
dotnet ef database update
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Database updated successfully" -ForegroundColor Green
} else {
    Write-Host "✗ Failed to update database" -ForegroundColor Red
    exit 1
}

# Display sample accounts
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Sample Accounts:" -ForegroundColor Yellow
Write-Host ""
Write-Host "Admin:" -ForegroundColor Cyan
Write-Host "  Email: admin@cargoflow.com" -ForegroundColor White
Write-Host "  Password: Admin@123" -ForegroundColor White
Write-Host ""
Write-Host "Customer:" -ForegroundColor Cyan
Write-Host "  Email: customer@test.com" -ForegroundColor White
Write-Host "  Password: Customer@123" -ForegroundColor White
Write-Host ""
Write-Host "Driver:" -ForegroundColor Cyan
Write-Host "  Email: driver@test.com" -ForegroundColor White
Write-Host "  Password: Driver@123" -ForegroundColor White
Write-Host ""
Write-Host "Sample Data Included:" -ForegroundColor Yellow
Write-Host "  • 4 Customers" -ForegroundColor White
Write-Host "  • 4 Drivers" -ForegroundColor White
Write-Host "  • 5 Sample Bookings (various statuses)" -ForegroundColor White
Write-Host "  • Location tracking data" -ForegroundColor White
Write-Host "  • Notifications" -ForegroundColor White
Write-Host ""

# Ask if user wants to run the application
$run = Read-Host "Do you want to run the application now? (Y/n)"
if ($run -ne "n" -and $run -ne "N") {
    Write-Host ""
    Write-Host "Starting CargoFlow..." -ForegroundColor Yellow
    Write-Host "Application will be available at:" -ForegroundColor Cyan
    Write-Host "  • https://localhost:5001" -ForegroundColor White
    Write-Host "  • http://localhost:5000" -ForegroundColor White
    Write-Host ""
    Write-Host "Press Ctrl+C to stop the application" -ForegroundColor Yellow
    Write-Host ""
    dotnet run
} else {
    Write-Host ""
    Write-Host "To run the application later, use:" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor White
    Write-Host ""
}
