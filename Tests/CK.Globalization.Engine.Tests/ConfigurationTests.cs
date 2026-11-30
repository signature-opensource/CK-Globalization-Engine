using CK.Core;
using CK.Setup;
using CK.Testing;
using NUnit.Framework;
using Shouldly;
using System.Linq;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.Globalization.Engine.Tests;

[TestFixture]
public class ConfigurationTests
{
    [SetUp]
    [TearDown]
    public void ClearCache() => GlobalizationTestHelper.ClearCultures();

    [Test]
    public void active_cultures_are_parsed_from_the_configured_names()
    {
        var configuration = new GlobalizationConfiguration { ActiveCultures = ["fr, de", "FR", " es "] };
        GlobalizationEngineAttributeImpl.GetActiveCultures( configuration ).Select( c => c.Name ).ShouldBe( ["fr", "de", "es"], ignoreOrder: true );
        GlobalizationEngineAttributeImpl.GetActiveCultures( new GlobalizationConfiguration() ).ShouldBeEmpty();
    }

    [Test]
    public async Task the_engine_runs_with_the_Globalization_singleton_configured_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration();
        var result = await GlobalizationTestHelper.RunSuccessfullyAsync( config, GlobalizationTestHelper.Ckonf( "\"fr\"" ) );
        var map = result.LoadMap();
        await using var services = map.CreateAutomaticServices();
        map.StObjs.Obtain<GlobalizationTranslationInstaller>().ShouldNotBeNull();
    }

    [Test]
    public async Task an_invalid_configuration_fails_the_build_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration();
        var ckonf = ImmutableConfigurationSection.CreateFromJson( "ckonf", """{ "App": { "Singletons": { "Globalization": { "Cultures": "fr" } } } }""" );
        using( TestHelper.Monitor.CollectTexts( out var texts ) )
        {
            (await GlobalizationTestHelper.RunAsync( config, ckonf )).Status.ShouldBe( RunStatus.Failed );
            texts.ShouldContain( t => t.Contains( "Unknown key 'ckonf:App:Singletons:Globalization:Cultures'" ) );
        }
    }
}
