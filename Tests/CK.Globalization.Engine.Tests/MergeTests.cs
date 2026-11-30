using CK.Core;
using CK.Setup;
using CK.Testing;
using NUnit.Framework;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.Globalization.Engine.Tests;

[TestFixture]
public class MergeTests
{
    [SetUp]
    [TearDown]
    public void ClearCache()
        => typeof( NormalizedCultureInfo )
            .GetMethod( "ClearCache", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static )!
            .Invoke( null, null );

    [Test]
    public async Task package_locales_are_merged_and_registered_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration( typeof( SampleLocalePackage ) );

        var result = await GlobalizationTestHelper.RunSuccessfullyAsync( config, GlobalizationTestHelper.Ckonf( "\"fr\"" ) );
        var map = result.LoadMap();
        await using var services = map.CreateAutomaticServices();

        var s = new TranslationService();
        var fr = NormalizedCultureInfo.EnsureNormalizedCultureInfo( "fr" );

        var greeting = await s.TranslateAsync( new CodeString( fr, $"Hello {2}", "Engine.Sample.Greeting" ) );
        greeting.Text.ShouldBe( "Bonjour 2" );
        // Perfect (not Good): the requested culture "fr" is the EXACT culture carrying the merged format.
        // Good would require a parent/sibling fallback (e.g. requesting "fr-FR" against a format on "fr").
        greeting.TranslationQuality.ShouldBe( MCString.Quality.Perfect );

        var farewell = await s.TranslateAsync( new CodeString( fr, $"Goodbye", "Engine.Sample.Farewell" ) );
        farewell.Text.ShouldBe( "Au revoir" );
    }

    [Test]
    public async Task an_attribute_of_another_kind_that_implements_ILocalePackageAttribute_brings_its_locales_Async()
    {
        // OtherKindLocalePackage is decorated with [OtherKindPackage] (an ILocalePackageAttribute), not [LocalePackage].
        var config = GlobalizationTestHelper.CreateConfiguration( typeof( OtherKindLocalePackage ), typeof( SampleLocalePackage ) );

        // The active cultures as an array.
        var result = await GlobalizationTestHelper.RunSuccessfullyAsync( config, GlobalizationTestHelper.Ckonf( """[ "fr" ]""" ) );
        var map = result.LoadMap();
        await using var services = map.CreateAutomaticServices();

        var s = new TranslationService();
        var fr = NormalizedCultureInfo.EnsureNormalizedCultureInfo( "fr" );
        var greeting = await s.TranslateAsync( new CodeString( fr, "Hello", "Engine.OtherKind.Greeting" ) );
        greeting.Text.ShouldBe( "Salut" );
        greeting.TranslationQuality.ShouldBe( MCString.Quality.Perfect );
        var farewell = await s.TranslateAsync( new CodeString( fr, $"Goodbye", "Engine.Sample.Farewell" ) );
        farewell.Text.ShouldBe( "Au revoir" );
    }
}
