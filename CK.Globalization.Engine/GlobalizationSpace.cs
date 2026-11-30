using CK.Core;
using CK.Globalization;
using CK.TypeCache;

namespace CK.Setup;

/// <summary>
/// The Globalization space of an App: the packages whose server locales are merged, and the configuration of the
/// App (<see cref="GlobalizationConfiguration"/>). This is a builder (a product of <see cref="GlobalizationEngineAttributeImpl"/>):
/// an action that takes it can register more packages, the closed space is merged and emitted once every action that
/// takes it has been called.
/// </summary>
public sealed class GlobalizationSpace
{
    readonly ResSpaceConfiguration _resSpace;
    readonly GlobalizationConfiguration _configuration;
    bool _hasError;

    internal GlobalizationSpace( GlobalizationConfiguration configuration, ResSpaceConfiguration resSpace )
    {
        _configuration = configuration;
        _resSpace = resSpace;
    }

    /// <summary>
    /// Gets the configuration of the App (the Compile view of its <c>"Singletons:Globalization"</c>).
    /// </summary>
    public GlobalizationConfiguration Configuration => _configuration;

    /// <summary>
    /// Registers a package whose server locales (its <c>Res/locales/*.jsonc</c>) are merged. A failed registration is
    /// an error (logged): the space can't be merged.
    /// </summary>
    /// <param name="monitor">The monitor to use.</param>
    /// <param name="package">The package type (an <see cref="IResourceGroup"/> of the App).</param>
    /// <returns>True on success, false on error.</returns>
    public bool RegisterPackage( IActivityMonitor monitor, ICachedType package )
    {
        Throw.CheckNotNullArgument( monitor );
        Throw.CheckNotNullArgument( package );
        if( _resSpace.FindByType( package ) != null ) return true;
        if( _resSpace.RegisterPackage( monitor, package, defaultTargetPath: default ) != null ) return true;
        _hasError = true;
        return false;
    }

    internal void SetError() => _hasError = true;

    internal bool HasError => _hasError;

    internal ResSpaceConfiguration ResSpace => _resSpace;
}
