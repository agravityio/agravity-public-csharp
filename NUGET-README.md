# Agravity.Public

The official .NET client for the **Agravity Public API** – programmatic access to the Agravity digital asset management platform for integrations, portals and third-party applications.

## Installation

```shell
dotnet add package Agravity.Public
```

Targets .NET 8, .NET 9, .NET 10 and .NET Standard 2.0 (so it also runs on .NET Framework).

## Quick start

```csharp
using Agravity.Public.Api;
using Agravity.Public.Client;

var config = new Configuration
{
    BasePath = "https://<your-agravity-instance>/api"
};
config.ApiKey.Add("x-functions-key", "YOUR_API_KEY");

var assets = new PublicAssetManagementApi(config);
var result = await assets.HttpAssetsGetAsync(limit: 10);

foreach (var asset in result.Page)
    Console.WriteLine(asset.Name);
```

Every request needs an API key, sent as the `x-functions-key` header (or the `code` query parameter).

## What you can do

| Area | Examples |
| --- | --- |
| **Assets** | Create, upload, update, delete; bulk updates; availability |
| **Asset operations** | Blobs (thumbnail, optimized, original), resize, image editing, download formats |
| **Versioning & publishing** | Create and restore versions; publish to CDN or Vimeo |
| **Relations** | Hierarchical and standard asset relations and relation types |
| **Collections** | Hierarchical collections, collection types and items |
| **Search** | Full-text search with facets, filters, sorting; saved searches |
| **AI** | Reverse image search for similar assets |
| **Sharing** | Shared collections and quick shares with expiry, password and download limits |
| **Portals** | Portal configuration, theming, ZIP downloads |
| **Secure upload** | Validated uploads with SAS tokens |
| **Helpers** | Translations, static and user-defined lists, deleted-entity tracking |

## Documentation

- [API reference (all endpoints and models)](https://github.com/agravityio/agravity-public-csharp/blob/main/README.md#documentation-for-api-endpoints)
- [Changelog](https://github.com/agravityio/agravity-public-csharp/blob/main/changelog.md)
- [Source code](https://github.com/agravityio/agravity-public-csharp)

## Support

Questions or integration help: [support@agravity.io](mailto:support@agravity.io) · [agravity.io](https://agravity.io)

© Agravity GmbH. Licensed under MIT.
