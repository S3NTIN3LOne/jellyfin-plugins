using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.MediaBar.Configuration
{
    public enum MediaBarState
    {
        Disabled,
        Enabled,
    }
    
    public class PluginConfiguration : BasePluginConfiguration
    {
        public const string EmbeddedVersion = "embedded";

        public MediaBarState Enabled { get; set; } = MediaBarState.Enabled;

        public string VersionString { get; set; } = EmbeddedVersion;

        public bool AllowUnpinnedRefs { get; set; } = false;

        public static bool UsesEmbeddedAssets(string? version, bool allowUnpinnedRefs)
        {
            version = version?.Trim();

            if (string.IsNullOrWhiteSpace(version) ||
                string.Equals(version, EmbeddedVersion, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // main/latest predate the embedded assets; configs that saved them meant
            // "newest", which is the embedded copy unless the admin opts back in
            return !allowUnpinnedRefs &&
                   (string.Equals(version, "main", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(version, "latest", StringComparison.OrdinalIgnoreCase));
        }

        public bool UseAvatarsFile { get; set; } = true;

        public string AvatarsPlaylist { get; set; } = string.Empty;
        
        public WebConfig WebConfig { get; set; } = new WebConfig();
    }

    public class WebConfig
    {
        // Client preserves existing client preferences and playlist selection.
        public string SelectionMode { get; set; } = "Client";
        public string SeasonalTheme { get; set; } = "None";
        public string[] HalloweenMovieIds { get; set; } = Array.Empty<string>();
        public string[] ChristmasMovieIds { get; set; } = Array.Empty<string>();
        public bool EnableSeasonalGarland { get; set; } = true;
        public int ItemCount { get; set; } = 10;
        public string MediaCategory { get; set; } = "All";
        public string[] LibraryNames { get; set; } = Array.Empty<string>();
        public int TvHeightPercent { get; set; } = 50;

        public ImageSvgs ImageSvgs { get; set; } = new ImageSvgs();
        
        public int ShuffleInterval { get; set; } = -1;
        
        public int RetryInterval { get; set; } = -1;
        
        public int MinSwipeDistance { get; set; } = -1;
        
        public int LoadingCheckInterval { get; set; } = -1;
        
        public int MaxPlotLength { get; set; } = -1;

        public int MaxMovies { get; set; } = -1;
        
        public int MaxTvShows { get; set; } = -1;

        public int MaxItems { get; set; } = -1;

        public int PreloadCount { get; set; } = -1;
        
        public int FadeTransitionDuration { get; set; } = -1;

        public bool SlideAnimationEnabled { get; set; } = true;
        
        public bool SyncPageBackdrop { get; set; } = false;

        public bool EnableTrailers { get; set; } = true;
    }

    public class ImageSvgs
    {
        public string? ImdbLogo { get; set; } = null;

        public string? TomatoLogo { get; set; } = null;

        public string? FreshTomato { get; set; } = null;
        
        public string? RottenTomato { get; set; } = null;
    }
}
