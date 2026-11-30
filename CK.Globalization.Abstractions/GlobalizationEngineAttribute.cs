using CK.Core;
using System;

namespace CK.Globalization;

/// <summary>
/// Binds <see cref="GlobalizationConfiguration"/> to its engine: its implementation (CK.Setup.GlobalizationEngineAttributeImpl
/// in CK.Globalization.Engine) merges the server locales of every App that contains the decorated type.
/// </summary>
[AttributeUsage( AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class GlobalizationEngineAttribute : EngineAttribute
{
    /// <summary>
    /// Initializes a new <see cref="GlobalizationEngineAttribute"/>.
    /// </summary>
    public GlobalizationEngineAttribute()
        : base( "CK.Setup.GlobalizationEngineAttributeImpl, CK.Globalization.Engine" )
    {
    }
}
