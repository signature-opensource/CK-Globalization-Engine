using CK.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CK.Globalization;

/// <summary>
/// The "Globalization" configurable singleton of an App: the back-end translations of the App. The server locales of
/// the packages of the App (the types decorated by an <see cref="ILocalePackageAttribute"/>) are merged at build time
/// for its active cultures, and the generated code registers them at start.
/// <para>
/// It is configured by the root key <c>"Globalization"</c> of the App (it is its own configuration model):
/// <code>
/// "Globalization": { "ActiveCultures": "fr, en" }   // Or an array of culture names.
/// </code>
/// It has no activation: it applies in every App whose type set holds it. Without configured cultures, the active
/// cultures are the ones of the locale files of the packages (their <c>Res/locales/{culture}.jsonc</c>).
/// </para>
/// <para>
/// It is a singleton service of the App: whoever depends on it receives it configured.
/// </para>
/// </summary>
[ConfigurableSingleton( "Globalization" )]
[GlobalizationEngine]
public sealed class GlobalizationConfiguration : IConfigurableSingletonAutoService
{
    IReadOnlyList<NormalizedCultureInfo>? _cultures;

    /// <summary>
    /// Gets the active cultures of the App: the cultures whose translations are merged (a comma separated string or an
    /// array of culture names). When empty (the default), the cultures of the locale files of the packages are active.
    /// <para>
    /// This is a <see cref="ConfigurationLevel.Compile"/> value: the build merges the translations of these cultures.
    /// </para>
    /// </summary>
    [Compile]
    public IReadOnlyList<string> ActiveCultures { get; init; } = [];

    /// <summary>
    /// Gets the configured <see cref="ActiveCultures"/> as cultures: each name (a name may be a comma separated list) is
    /// trimmed, the empty ones are dropped, and they are deduplicated (case insensitive). Empty when no culture is
    /// configured: the active cultures are then the ones of the locale files of the packages, that only the build knows.
    /// <para>
    /// This is derived from <see cref="ActiveCultures"/> (it is not a key of the configuration), computed on its first
    /// read.
    /// </para>
    /// </summary>
    public IReadOnlyList<NormalizedCultureInfo> Cultures => _cultures ??= ActiveCultures.SelectMany( n => n.Split( ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries ) )
                                                                                         .Distinct( StringComparer.OrdinalIgnoreCase )
                                                                                         .Select( NormalizedCultureInfo.EnsureNormalizedCultureInfo )
                                                                                         .ToArray();
}
