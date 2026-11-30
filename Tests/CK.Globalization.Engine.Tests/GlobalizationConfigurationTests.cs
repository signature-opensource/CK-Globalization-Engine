using CK.Core;
using NUnit.Framework;
using Shouldly;
using System.Linq;

namespace CK.Globalization.Engine.Tests;

[TestFixture]
public class GlobalizationConfigurationTests
{
    static UserMessageCollector Collector() => new UserMessageCollector( new CurrentCultureInfo( new TranslationService(), NormalizedCultureInfo.CodeDefault ) );

    static GlobalizationConfiguration? Read( string json, UserMessageCollector collector )
    {
        ConfigurationModelReader.TryRead<GlobalizationConfiguration>( ImmutableConfigurationSection.CreateFromJson( "Singletons", "Globalization", json ),
                                                                      "Singletons:Globalization",
                                                                      collector,
                                                                      out var configuration );
        return configuration;
    }

    [TestCase( """{ "ActiveCultures": "fr, fr-CA" }""" )]
    [TestCase( """{ "ActiveCultures": [ "fr", "fr-CA" ] }""" )]
    public void the_active_cultures_are_a_comma_separated_string_or_an_array( string json )
    {
        var configuration = Read( json, Collector() ).ShouldNotBeNull();
        string.Join( ", ", configuration.ActiveCultures ).ShouldBe( "fr, fr-CA" );
    }

    [Test]
    public void an_unknown_key_is_an_error()
    {
        var collector = Collector();
        Read( """{ "Cultures": "fr" }""", collector ).ShouldBeNull();
        collector.UserMessages.Single( m => m.Level == UserMessageLevel.Error ).Text
                 .ShouldBe( "Unknown key 'Singletons:Globalization:Cultures': the keys of 'Singletons:Globalization' are ActiveCultures." );
    }

    [Test]
    public void the_description_of_the_configuration()
    {
        var d = ConfigurationModelDescription.Get( typeof( GlobalizationConfiguration ) );
        var activeCultures = d.Find( "ActiveCultures" ).ShouldNotBeNull();
        activeCultures.Kind.ShouldBe( ConfigurationPropertyKind.List );
        activeCultures.Level.ShouldBe( ConfigurationLevel.Compile );
        ConfigurationModelSchema.ToJsonSchema( d )["properties"]!["ActiveCultures"].ShouldNotBeNull();
    }
}
