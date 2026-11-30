using CK.Core;
using CK.Setup;
using CK.Testing;
using Shouldly;
using System;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.Globalization.Engine.Tests;

static class GlobalizationTestHelper
{
    /// <summary>
    /// Creates the engine configuration of a test: the "Globalization" singleton, its installer and the given types.
    /// </summary>
    /// <param name="types">The other types of the App.</param>
    /// <returns>The engine configuration.</returns>
    public static EngineConfiguration CreateConfiguration( params Type[] types )
    {
        var config = TestHelper.CreateDefaultEngineConfiguration();
        config.FirstBinPath.Types.Add( typeof( GlobalizationConfiguration ) );
        config.FirstBinPath.Types.Add( typeof( GlobalizationTranslationInstaller ) );
        foreach( var t in types ) config.FirstBinPath.Types.Add( t );
        return config;
    }

    /// <summary>
    /// The configuration of the AppContext (a "ckonf.json") whose single App configures the active cultures of the
    /// "Globalization" singleton.
    /// </summary>
    /// <param name="activeCultures">The value of "ActiveCultures" (JSON): <c>"\"fr\""</c>, <c>"[ \"fr\", \"de\" ]"</c>.</param>
    /// <returns>The configuration.</returns>
    public static ImmutableConfigurationSection Ckonf( string activeCultures )
        => ImmutableConfigurationSection.CreateFromJson( "ckonf", $$"""{ "App": { "Singletons": { "Globalization": { "ActiveCultures": {{activeCultures}} } } } }""" );

    /// <summary>
    /// Runs the engine with the configuration of the AppContext (null for none: the defaults).
    /// </summary>
    /// <param name="config">The engine configuration.</param>
    /// <param name="appContext">The configuration of the AppContext.</param>
    /// <returns>The result.</returns>
    public static async Task<EngineResult> RunAsync( EngineConfiguration config, ImmutableConfigurationSection? appContext )
    {
        // A new generated assembly per run (it is loaded by the test), and the configuration of the AppContext is not in
        // the signature of the BinPath: the run is forced.
        config.GeneratedAssemblyName = EngineConfiguration.GeneratedAssemblyNamePrefix + DateTime.UtcNow.ToString( ".yMMdHHmsfffff" );
        config.ForceRun = true;
        return (await config.RunAsync( TestHelper.Monitor, appContextConfiguration: appContext )).ShouldNotBeNull( "The configuration is invalid." );
    }

    /// <summary>
    /// Runs the engine (see <see cref="RunAsync"/>): it must succeed.
    /// </summary>
    /// <param name="config">The engine configuration.</param>
    /// <param name="appContext">The configuration of the AppContext.</param>
    /// <returns>The result.</returns>
    public static async Task<EngineResult> RunSuccessfullyAsync( EngineConfiguration config, ImmutableConfigurationSection? appContext )
    {
        var r = await RunAsync( config, appContext );
        r.Status.ShouldNotBe( RunStatus.Failed );
        return r;
    }

    /// <summary>
    /// Clears the culture cache and the cached translations of <see cref="NormalizedCultureInfo"/>.
    /// </summary>
    public static void ClearCultures()
    {
        typeof( NormalizedCultureInfo )
            .GetMethod( "ClearCache", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static )!
            .Invoke( null, null );
        NormalizedCultureInfo.ClearCachedTranslations();
    }
}
