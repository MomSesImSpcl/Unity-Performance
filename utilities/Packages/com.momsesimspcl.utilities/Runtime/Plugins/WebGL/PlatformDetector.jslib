// Browser functions for Web (WebGL) builds, linked into the player by Unity's Emscripten build.
// Note: no C# code in this package calls them; PlatformDetector uses Application.isMobilePlatform since v5.
mergeInto(LibraryManager.library,
{
  /**
   * True if the browser runs on a phone, tablet or other handheld device, false otherwise.
   * Checks, in order: the user agent string, `navigator.userAgentData.mobile`, then touch input, a coarse pointer
   * and `window.orientation`, so a touch-screen laptop also counts as handheld.
   * Call it from C# with `[DllImport("__Internal")] private static extern bool IsHandheldDevice();` in a Web build only.
   * @returns {boolean} Whether the device looks handheld.
   */
  IsHandheldDevice: function()
  {
    const _userAgent = navigator.userAgent || navigator.vendor || window.opera;
    const _mobileRegex = /Android|BlackBerry|CriOS|IEMobile|iPad|iPhone|iPod|Mobile|mobile|Opera Mini|webOS|Windows Phone/i;
    
    if (_mobileRegex.test(_userAgent))
    {
        return true;
    }
    
    if (navigator.userAgentData && navigator.userAgentData.mobile) 
    {
        return true;
    }
    
    const _hasTouch = 'ontouchstart' in window || navigator.maxTouchPoints > 0 || navigator.msMaxTouchPoints > 0;
    const _isCoarsePointer = window.matchMedia && window.matchMedia('(pointer: coarse)').matches;
    const _hasOrientation = 'orientation' in window;
    
    return _hasTouch || _isCoarsePointer || _hasOrientation;
  }
});
