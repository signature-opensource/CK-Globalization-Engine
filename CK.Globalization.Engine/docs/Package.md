The engine of the "Globalization" singleton: it merges the translations of every package of an App decorated with an
`ILocalePackageAttribute` and generates the code that registers them per culture at startup.

It is an engine assembly, referenced by a build project. Main types: `GlobalizationEngineAttributeImpl` (the ReaDI
handler of `GlobalizationConfiguration`) and `GlobalizationSpace` (the packages of an App, a builder). The active
cultures are the configured ones (`"Globalization": { "ActiveCultures": "fr, en" }` in an App), otherwise the
ones of the locale files the packages ship.

See the [README](https://github.com/signature-opensource/CK-Globalization-Engine/blob/stable/CK.Globalization.Engine/README.md).
