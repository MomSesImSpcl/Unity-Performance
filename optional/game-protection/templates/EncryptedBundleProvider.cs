using System;
using System.ComponentModel;
using System.IO;
using UnityEngine;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;

/// <summary>
/// Lets Addressables read local bundles that <see cref="EncryptedBundleStream.Encrypt"/> wrote. Choose it in the group as Asset Bundle Provider
/// and set <see cref="KeyFor"/> before the first load. Remote bundles need a download of their own first.
/// Tested on Windows only. On Android local bundles lie packed inside the app, where the stream probably cannot open them.
/// </summary>
[DisplayName("Encrypted Bundle Provider")]
public sealed class EncryptedBundleProvider : ResourceProviderBase
{
    /// <summary>Returns the 32 bytes of the key for a file name.</summary>
    public static Func<string, byte[]> KeyFor { get; set; }

    /// <inheritdoc/>
    public override Type SceneDependencyResourceType => typeof(IAssetBundleResource);

    /// <inheritdoc/>
    public override Type GetDefaultType(IResourceLocation location) => typeof(IAssetBundleResource);

    /// <inheritdoc/>
    public override void Provide(ProvideHandle handle) => new Bundle(handle);

    /// <inheritdoc/>
    public override void Release(IResourceLocation location, object asset) => (asset as Bundle)?.Unload();

    private sealed class Bundle : IAssetBundleResource
    {
        private readonly EncryptedBundleStream _stream;
        private readonly AssetBundleCreateRequest _request;
        private ProvideHandle _handle;
        private bool _isDone;

        public Bundle(ProvideHandle handle)
        {
            _handle = handle;
            string path = handle.ResourceManager.TransformInternalId(handle.Location);
            _stream = new EncryptedBundleStream(path, KeyFor(Path.GetFileName(path)));
            _request = AssetBundle.LoadFromStreamAsync(_stream, 0, 65536);
            handle.SetWaitForCompletionCallback(Finish);
            _request.completed += _ => Finish();
        }

        public AssetBundle GetAssetBundle() => _request.assetBundle;

        /// <summary>Asking for the bundle ends the asynchronous load at once, so WaitForCompletion gets here too.</summary>
        private bool Finish()
        {
            if (_isDone) return true;
            _isDone = true;
            bool isLoaded = _request.assetBundle != null;
            if (!isLoaded) _stream.Dispose();
            _handle.Complete(isLoaded ? this : null, isLoaded, isLoaded ? null : new InvalidDataException("No bundle in " + _handle.Location.InternalId));
            return true;
        }

        /// <summary>The bundle first: Unity may read from the stream until then.</summary>
        public void Unload()
        {
            _request.assetBundle.Unload(true);
            _stream.Dispose();
        }
    }
}
