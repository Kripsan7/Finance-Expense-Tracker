# PowerShell script to run the FinanceExpenseTracker project locally
# Usage: Right-click and Run with PowerShell or run from terminal: .\RUN-LOCAL.ps1

try {
    Write-Host "Restoring packages..."
    dotnet restore

    Write-Host "Running the FinanceExpenseTracker web app (project: FinanceExpenseTracker/FinanceExpenseTracker.csproj)"
    dotnet run --project FinanceExpenseTracker\FinanceExpenseTracker.csproj
} catch {
    Write-Host "Error running the project: $_"
    exit 1
}