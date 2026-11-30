# CK-Globalization-Engine

[![Licence](https://img.shields.io/github/license/signature-opensource/CK-Globalization-Engine.svg)](LICENSE)

Composes the backend translations of every package at build time, so that an application starts with its
per-culture formats already registered.

| Package | Description | Latest stable |
|---------|-------------|---------------|
| [CK.Globalization.Abstractions](CK.Globalization.Abstractions/README.md) | `ILocalePackageAttribute` and `[LocalePackage]` (a package that carries translations) and the "Globalization" singleton (`GlobalizationConfiguration`). | [![nuget](https://img.shields.io/nuget/v/CK.Globalization.Abstractions.svg?label=CK.Globalization.Abstractions)](https://www.nuget.org/packages/CK.Globalization.Abstractions/) |
| [CK.Globalization.Engine](CK.Globalization.Engine/README.md) | The engine that merges the locales and generates their registration. | [![nuget](https://img.shields.io/nuget/v/CK.Globalization.Engine.svg?label=CK.Globalization.Engine)](https://www.nuget.org/packages/CK.Globalization.Engine/) |
| [CK.Globalization.StObj](CK.Globalization.StObj/README.md) | Deprecated: replaced by CK.Globalization.Abstractions. | |
