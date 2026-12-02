# Budgetly

A personal-budget dashboard built with .NET 10 and Blazor WebAssembly. It follows the black, white, grey, and red visual system from the supplied portfolio and budget-report references.

## Included in this first build

- Account dashboard with income, expenses, remaining budget, category spending, and recent activity
- Add income and expense entries from the overview
- Full transaction ledger
- A print-designed monthly report; choose **Save as PDF** in the browser dialog to download it
- Netlify configuration for static Blazor deployment

## Run locally

```powershell
dotnet run
```

## Deploy

Netlify should use the included `netlify.toml`. It runs `dotnet publish -c Release -o publish` and publishes `publish/wwwroot`. Point `mtanviranjum.tech` at the Netlify site after the initial deploy.

## Production account system

This starter is intentionally a static frontend, which makes it compatible with Netlify. The transaction experience currently starts with illustrative data and uses browser-side state only. A real account system needs a separately hosted ASP.NET Core API with ASP.NET Identity, PostgreSQL, and secure HTTP-only authentication cookies (Netlify cannot run a persistent ASP.NET API). The next build milestone is to add that API and connect it to this frontend on an ASP.NET host such as Azure App Service or Render.
