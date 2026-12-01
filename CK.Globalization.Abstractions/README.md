# CK.Globalization.Abstractions

What a package references to bring its back-end translations into an application, and the "Globalization" singleton
of an App that configures their merge. The behavior is in the engine,
[CK.Globalization.Engine](../CK.Globalization.Engine/README.md) (`[assembly: RequiredEngine( "CK.Globalization.Engine" )]`):
this package holds declarations only.

## The packages that carry locales

A package (a type that implements `IResourceGroup`) ships its translations next to its source file, one file per
culture plus `default`:

```
LocaleAttrPackage.cs
Res/locales/default.jsonc     { "Engine.LocaleAttr.Greeting": "Hello" }
Res/locales/fr.jsonc          { "Engine.LocaleAttr.Greeting": "Bonjour" }
```

and its type is decorated by an attribute that implements `ILocalePackageAttribute`:

```csharp
public interface ILocalePackageAttribute : IEmbeddedResourceTypeAttribute
{
}
```

- **`[LocalePackage]`** (`LocalePackageAttribute`) is the plain one: a sealed attribute whose `CallerFilePath` gives the
  `Res/` folder of the decorated type.

  ```csharp
  [LocalePackage]
  public class LocaleAttrPackage : IResourceGroup
  {
  }
  ```

- **Any attribute can implement it:** the attribute of another kind of package brings the server locales of the types it
  decorates the same way.

The attribute registers nothing: the package is a type of the App (the types of its assembly are in the App when the
assembly is reached), and the engine selects every type of the App that carries such an attribute. A decorated type
that is not a resource group fails the build.

## The "Globalization" singleton

`GlobalizationConfiguration` is the "Globalization" configurable singleton of an App
(`[ConfigurableSingleton( "Globalization" )]`): a singleton service that is its own configuration model (an
`IConfigurableSingletonAutoService`):

```csharp
[ConfigurableSingleton( "Globalization" )]
[GlobalizationEngine]
public sealed class GlobalizationConfiguration : IConfigurableSingletonAutoService
{
    [Compile]
    public IReadOnlyList<string> ActiveCultures { get; init; } = [];

    // Derived from ActiveCultures: not a key.
    public IReadOnlyList<NormalizedCultureInfo> Cultures => ...
}
```

It is configured by the root key `"Globalization"` of an App of the builder's `ckonf.json`:

```jsonc
"Globalization": { "ActiveCultures": "fr, en" }   // Or an array of culture names.
```

- **No activation:** it applies in every App whose type set holds it (an App that references a package that carries
  locales references this package). Without a section, it has its defaults.
- **`ActiveCultures`** is a `Compile` value: the build merges the translations of these cultures, and only them (a strict
  allowlist). When empty, the active cultures are the ones of the locale files of the packages
  (`Res/locales/{culture}.jsonc`).
- **`Cultures`** are the configured `ActiveCultures` as `NormalizedCultureInfo` (each name split on commas, trimmed,
  deduplicated). It is a derived property: a property without a public setter is never a key of the configuration.
- **A service of the App:** the generated code creates it, sets its values and registers it: whoever depends on it
  receives it configured.
- **`[GlobalizationEngine]`** (`GlobalizationEngineAttribute`) binds it to its engine handler.

## Requires.

- `CK.AppBuilder.Abstractions` for the engine attribute, `[ConfigurableSingleton]`, `IConfigurableSingletonAutoService`
  and `[Compile]`, `CK.EmbeddedResources.Abstractions` for `IEmbeddedResourceTypeAttribute` and `CK.Globalization` for
  `NormalizedCultureInfo`.
