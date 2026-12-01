using CK.Core;
using CK.Setup;
using CK.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;
using System.Collections.Generic;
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
    public void the_cultures_are_derived_from_the_configured_names()
    {
        var configuration = new GlobalizationConfiguration { ActiveCultures = ["fr, de", "FR", " es "] };
        configuration.Cultures.Select( c => c.Name ).ShouldBe( ["fr", "de", "es"], ignoreOrder: true );
        new GlobalizationConfiguration().Cultures.ShouldBeEmpty();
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
    public async Task the_Globalization_singleton_is_a_service_of_the_App_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration();
        var result = await GlobalizationTestHelper.RunSuccessfullyAsync( config, GlobalizationTestHelper.Ckonf( "\"fr\"" ) );
        var map = result.LoadMap();
        // The host gives its configuration to its startup services: the generated code creates the singleton and sets
        // its values (the build burns the Compile ones and gives them to the host's configuration).
        var startup = new SimpleServiceContainer();
        startup.Add( typeof( IConfiguration ),
                     new ConfigurationBuilder()
                            .AddInMemoryCollection( new Dictionary<string, string?> { ["Globalization:ActiveCultures"] = "fr, de" } )
                            .Build() );
        await using var services = map.CreateAutomaticServices( startupServices: startup );
        var configuration = services.Services.GetRequiredService<GlobalizationConfiguration>();
        configuration.Cultures.Select( c => c.Name ).ShouldBe( ["fr", "de"] );

        // Without configuration: its defaults.
        await using var defaults = map.CreateAutomaticServices();
        defaults.Services.GetRequiredService<GlobalizationConfiguration>().Cultures.ShouldBeEmpty();
    }

    [Test]
    public async Task an_invalid_configuration_fails_the_build_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration();
        var ckonf = ImmutableConfigurationSection.CreateFromJson( "ckonf", """{ "App": { "Globalization": { "Cultures": "fr" } } }""" );
        using( TestHelper.Monitor.CollectTexts( out var texts ) )
        {
            (await GlobalizationTestHelper.RunAsync( config, ckonf )).Status.ShouldBe( RunStatus.Failed );
            texts.ShouldContain( t => t.Contains( "Unknown key 'ckonf:App:Globalization:Cultures'" ) );
        }
    }
}
