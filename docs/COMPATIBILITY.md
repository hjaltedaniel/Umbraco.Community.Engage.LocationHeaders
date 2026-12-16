# Umbraco compatibility

| Umbraco CMS | Umbraco Engage | Package assembly |
| --- | --- | --- |
| 13.x | 13.x | .NET 8 |
| 17.x | 17.x | .NET 10 |
| 18.x | 18.x | .NET 10 |
| 19.x | 19.x | .NET 11 |

The .NET 10 assembly supports both Umbraco 17 and 18. Its dependencies retain the Umbraco 17 minimum so installing it does not require an upgrade to Umbraco 18. On an Umbraco 18 site, install the matching Engage 18 version before adding this package.

The .NET 11 assembly runs after Engage 19’s infrastructure composer so it can replace the default location extractor.

Run the compatibility tests against CMS and Engage 18 on .NET 10 and CMS and Engage 19 on .NET 11 to verify extractor registration and location extraction.

```sh
dotnet test compatibility/Umbraco.Tests.csproj
```

Support for each Umbraco major version ends when that Umbraco version reaches end of life, as published in the [Umbraco support policy](https://umbraco.com/products/knowledge-center/long-term-support-and-end-of-life/).
