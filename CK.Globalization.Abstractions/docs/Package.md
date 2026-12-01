The back-end translations of a CKomposable application: the attributes that bring the server locales of a package into
the build-time merge, and the "Globalization" configurable singleton of an App that configures it.

Main types: `ILocalePackageAttribute` (any attribute that brings the `Res/locales/*.jsonc` of the type it decorates),
`[LocalePackage]` (the plain one) and `GlobalizationConfiguration` (the "Globalization" singleton, its `ActiveCultures`
configured by the root key `"Globalization"` of an App). Its engine is CK.Globalization.Engine.

See the [README](https://github.com/signature-opensource/CK-Globalization-Engine/blob/stable/CK.Globalization.Abstractions/README.md).
