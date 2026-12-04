# stevanfreeborn.com

Personal website for [Stevan Freeborn](https://stevanfreeborn.com), built with .NET 11, ASP.NET Core Minimal APIs, and [JsxCore](https://github.com/davidwhitney/JsxCore), packaged as a chiseled .NET container and deployed behind an nginx reverse proxy.

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (`11.0.100` or later)

## Local Development

```powershell
dotnet run --project src/StevanFreeborn.Web/StevanFreeborn.Web.csproj
```

## Running Tests

Build the solution:

```powershell
dotnet build -c Release
```

Run integration tests:

```powershell
dotnet test tests/StevanFreeborn.Web.Tests/StevanFreeborn.Web.Tests.csproj -c Release
```

Install Playwright Chromium (first time only) and run E2E tests:

```powershell
pwsh tests/StevanFreeborn.E2E.Tests/bin/Release/net11.0/playwright.ps1 install chromium
dotnet test tests/StevanFreeborn.E2E.Tests/StevanFreeborn.E2E.Tests.csproj -c Release
```

## Container Publishing & Deployment

Publish the container image using the .NET SDK's built-in container support:

```powershell
dotnet publish src/StevanFreeborn.Web/StevanFreeborn.Web.csproj `
  -c Release `
  -t:PublishContainer `
  /p:PublishContainer=true `
  /p:ContainerArchiveOutputPath=./artifacts/container.tar.gz
```

See [deploy/nginx/stevanfreeborn.com](deploy/nginx/stevanfreeborn.com) for the nginx reverse proxy configuration and [.github/workflows/deploy.yml](.github/workflows/deploy.yml) for automated Docker Hub publishing and VPS deployment.
