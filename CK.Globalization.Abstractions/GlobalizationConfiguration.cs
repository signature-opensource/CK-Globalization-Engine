using CK.Core;
using System.Collections.Generic;

namespace CK.Globalization;

/// <summary>
/// The "Globalization" singleton of an App: the back-end translations of the App. The server locales of the packages
/// of the App (the types decorated by an <see cref="ILocalePackageAttribute"/>) are merged at build time for its
/// active cultures, and the generated code registers them at start.
/// <para>
/// It is configured in the <c>"Singletons"</c> of the App (it is its own configuration model):
/// <code>
/// "Singletons": { "Globalization": { "ActiveCultures": "fr, en" } }   // Or an array of culture names.
/// </code>
/// It has no activation: it applies in every App whose type set holds it. Without configured cultures, the active
/// cultures are the ones of the locale files of the packages (their <c>Res/locales/{culture}.jsonc</c>).
/// </para>
/// </summary>
[ConfigurationSection( "Globalization" )]
[GlobalizationEngine]
public sealed class GlobalizationConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the active cultures of the App: the cultures whose translations are merged (a comma separated string or an
    /// array of culture names). When empty (the default), the cultures of the locale files of the packages are active.
    /// <para>
    /// This is a <see cref="ConfigurationLevel.Compile"/> value: the build merges the translations of these cultures.
    /// </para>
    /// </summary>
    [Compile]
    public IReadOnlyList<string> ActiveCultures { get; init; } = [];
}
