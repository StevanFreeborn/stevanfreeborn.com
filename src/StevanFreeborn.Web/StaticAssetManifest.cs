using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace StevanFreeborn.Web;

/// <summary>
/// Derives a single content hash for every embedded resource in an assembly.
/// Adding, removing, or changing any asset produces a new version, so cache-busting
/// does not require registering each file individually.
/// </summary>
internal sealed class StaticAssetManifest
{
  private StaticAssetManifest(string version) => Version = version;

  public string Version { get; }

  public static StaticAssetManifest Create(Assembly assembly)
  {
    ArgumentNullException.ThrowIfNull(assembly);

    using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);

    foreach (var name in assembly.GetManifestResourceNames().Order(StringComparer.Ordinal))
    {
      hash.AppendData(Encoding.UTF8.GetBytes(name));

      using var stream = assembly.GetManifestResourceStream(name);

      if (stream is null)
      {
        continue;
      }

      var buffer = new byte[81920];
      int read;

      while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
      {
        hash.AppendData(buffer, 0, read);
      }
    }

    return new StaticAssetManifest(Convert.ToHexString(hash.GetHashAndReset())[..8].ToLowerInvariant());
  }
}
