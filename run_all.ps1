Write-Host "Pre-building the entire solution once to prevent concurrent build locks..." -ForegroundColor Green
dotnet build --configuration Debug

if ($LASTEXITCODE -ne 0) {
    Write-Error "Pre-build failed! Please fix build errors before running."
    exit 1
}

Write-Host "Launching services with --no-build..." -ForegroundColor Green
Start-Process powershell -ArgumentList "-NoExit -Command `"cd FlowerShop.CatalogService; dotnet run --no-build --urls http://localhost:5001`""
Start-Process powershell -ArgumentList "-NoExit -Command `"cd FlowerShop.OrderService; dotnet run --no-build --urls http://localhost:5002`""
Start-Process powershell -ArgumentList "-NoExit -Command `"cd FlowerShop.UserService; dotnet run --no-build --urls http://localhost:5003`""
Start-Process powershell -ArgumentList "-NoExit -Command `"dotnet run --no-build`""
