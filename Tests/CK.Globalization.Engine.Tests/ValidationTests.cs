using CK.Core;
using CK.Setup;
using CK.Testing;
using NUnit.Framework;
using Shouldly;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.Globalization.Engine.Tests;

[TestFixture]
public class ValidationTests
{
    [SetUp]
    [TearDown]
    public void ClearCache() => GlobalizationTestHelper.ClearCultures();

    [Test]
    public async Task malformed_positional_format_fails_the_build_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration( typeof( BadLocalePackage ) );
        var result = await GlobalizationTestHelper.RunAsync( config, GlobalizationTestHelper.Ckonf( "\"fr\"" ) );
        result.Status.ShouldBe( RunStatus.Failed );
    }

    [Test]
    public async Task orphan_key_in_culture_file_fails_the_build_Async()
    {
        // The merge already enforces this: a key in fr.jsonc that doesn't exist in default.jsonc
        // causes monitor.Error in ResourceContainerGlobalizationExtension.ReadSpecificSet, which
        // propagates as RunStatus.Failed. This test documents and protects that existing behavior.
        var config = GlobalizationTestHelper.CreateConfiguration( typeof( OrphanKeyLocalePackage ) );
        var result = await GlobalizationTestHelper.RunAsync( config, GlobalizationTestHelper.Ckonf( "\"fr\"" ) );
        result.Status.ShouldBe( RunStatus.Failed );
    }

    [Test]
    public async Task a_decorated_type_that_is_not_a_resource_group_fails_the_build_Async()
    {
        var config = GlobalizationTestHelper.CreateConfiguration( typeof( NotAPackage ) );
        using( TestHelper.Monitor.CollectTexts( out var texts ) )
        {
            (await GlobalizationTestHelper.RunAsync( config, null )).Status.ShouldBe( RunStatus.Failed );
            texts.ShouldContain( "[OtherKindPackage] can only decorate an IResourceGroup or IResourcePackage: 'CK.Globalization.Engine.Tests.NotAPackage' implements neither." );
        }
    }
}
