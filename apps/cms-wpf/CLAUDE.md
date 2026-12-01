# CLAUDE.md

WPF desktop port of the React CMS (`apps/cms`), talking to the .NET API in `services/api/Blog-Api`.
Windows-only (`net10.0-windows`), so it has its own solution (`Blog-Cms.slnx`), separate from the API's
Linux-built `Blog-Api.sln`.

The owner is using this project to learn WPF (first real WPF app). Build it up step by step: do only what
is asked, keep changes small, and don't scaffold features ahead of time.

## Commands

Run from this directory.

```sh
dotnet build
dotnet run --project Blog-Cms
```

## Setup

- MVVM via CommunityToolkit.Mvvm.
- DI via the Generic Host (`Microsoft.Extensions.Hosting`), built in `App.xaml.cs`; `MainWindow` is resolved
  from the container (no `StartupUri`).
- References `Blog-Api.Contracts` for the API's request/response DTOs.
