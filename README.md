# MyWebApp (ASP.NET Core) + Selenium UI tests + Azure Pipelines

This repository contains a minimal ASP.NET Core 7 web app and an NUnit-based Selenium UI test project. It also includes an Azure Pipelines YAML that builds, publishes, runs the UI tests (headless Chrome), and deploys to an Azure Web App.

Quick start (local):

1. Install .NET 7 SDK and the .NET 7 runtime. The projects target net7.0; ensure a matching runtime is installed so tests can run.
2. From the repository root run:

```powershell
dotnet restore
dotnet build -c Release src/MyWebApp/MyWebApp.csproj
dotnet publish src/MyWebApp/MyWebApp.csproj -c Release -o publish
# Start the app (adjust path if needed):
dotnet publish\MyWebApp.dll
```

Run tests (requires Chrome and chromedriver on PATH):

```powershell
# $env:TEST_BASE_URL = "http://localhost:5000"
dotnet test tests/MyWebApp.UI.Tests/MyWebApp.UI.Tests.csproj -c Release
```

Azure Pipelines:
- Create a service connection in Azure DevOps and set the pipeline variable `AZURE_SERVICE_CONNECTION` to its name.
- Create an Azure Web App and set pipeline variable `AZURE_WEBAPP_NAME` to the app name.
- Create a pipeline from `azure-pipelines.yml`.

Notes:
- The hosted Ubuntu agent includes Chrome. The package `Selenium.WebDriver.ChromeDriver` restores a matching chromedriver version. If tests fail due to driver mismatch, adjust the package version.
- On Windows use PowerShell to run the sample commands; when running locally ensure Chrome (or compatible) is installed. The tests run headless by default.
