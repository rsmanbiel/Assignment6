# Run Blazor Client
Write-Host "Starting Blazor Client on http://localhost:5000 and https://localhost:5001" -ForegroundColor Green
cd $PSScriptRoot
dotnet run --urls "http://localhost:5000;https://localhost:5001"

