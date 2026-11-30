using CK.Core;

namespace CK.Globalization;

/// <summary>
/// An attribute that brings the server locales of the type it decorates (its <c>Res/locales/*.jsonc</c>) into the
/// Globalization space of every App that contains the type: the build merges them for the active cultures of the App
/// (see <see cref="GlobalizationConfiguration"/>). The decorated type must be a package (an <see cref="IResourceGroup"/>),
/// whose resource container is given by the <see cref="IEmbeddedResourceTypeAttribute"/> (its <c>CallerFilePath</c>).
/// <para>
/// Any attribute can implement it: <see cref="LocalePackageAttribute"/> is the plain one, the attribute of another
/// kind of package can bring its server locales too.
/// </para>
/// </summary>
public interface ILocalePackageAttribute : IEmbeddedResourceTypeAttribute
{
}
