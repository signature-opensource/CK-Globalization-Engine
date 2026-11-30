using CK.Core;
using System;
using System.Runtime.CompilerServices;

namespace CK.Globalization;

/// <summary>
/// Decorates a backend resource package (a type implementing <see cref="IResourceGroup"/> or
/// <see cref="IResourcePackage"/>) that contributes a <c>Res/locales/*.jsonc</c> set to the build-time translation
/// merge of the Apps that contain it (see <see cref="ILocalePackageAttribute"/>). The <c>Res/</c> folder is the one
/// next to the source file of the decorated type.
/// </summary>
[AttributeUsage( AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class LocalePackageAttribute : Attribute, ILocalePackageAttribute
{
    /// <summary>
    /// Initializes a new <see cref="LocalePackageAttribute"/>.
    /// </summary>
    /// <param name="callerFilePath">Automatically set by the Roslyn compiler and used to compute the associated <c>Res/</c> folder.</param>
    public LocalePackageAttribute( [CallerFilePath] string? callerFilePath = null )
    {
        CallerFilePath = callerFilePath;
    }

    /// <inheritdoc />
    public string? CallerFilePath { get; }
}
