namespace Kuducopy.Core
{
    /// <summary>This app's own details, next to the shared AppInfo from kudu-common.</summary>
    public static partial class AppInfo
    {
        public const string Name = "KUDUCOPY";
        public const string RepoName = "kuducopy";
        /// <summary>What a new portable copy doesn't bring from this PC (it's made again when needed; any case).</summary>
        public static readonly string[] PortableLeaveOut = { "temp" };
    }
}
