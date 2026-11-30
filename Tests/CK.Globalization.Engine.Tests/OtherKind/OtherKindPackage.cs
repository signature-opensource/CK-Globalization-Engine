using CK.Core;
using System;
using System.Runtime.CompilerServices;

namespace CK.Globalization.Engine.Tests;

/// <summary>
/// An attribute of another kind (not <see cref="LocalePackageAttribute"/>) that brings the server locales of the type
/// it decorates: it implements <see cref="ILocalePackageAttribute"/>.
/// </summary>
[AttributeUsage( AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class OtherKindPackageAttribute : Attribute, ILocalePackageAttribute
{
    public OtherKindPackageAttribute( [CallerFilePath] string? callerFilePath = null )
    {
        CallerFilePath = callerFilePath;
    }

    public string? CallerFilePath { get; }
}

/// <summary>
/// A package of the other kind: its Res/locales (in its own OtherKind/ subfolder) are merged.
/// </summary>
[OtherKindPackage]
public class OtherKindLocalePackage : IResourceGroup
{
}

/// <summary>
/// Decorated but not a resource group: an error.
/// </summary>
[OtherKindPackage]
public class NotAPackage
{
}
