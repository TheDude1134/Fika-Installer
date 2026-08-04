using Fika_Installer.Models.Fika;
using System.Reflection;

namespace Fika_Installer
{
    public static class Installer
    {
        private static readonly string _versionMajor = Assembly.GetExecutingAssembly().GetName().Version.Major.ToString();
        private static readonly string _versionMinor = Assembly.GetExecutingAssembly().GetName().Version.Minor.ToString();
        private static readonly string _versionBuild = Assembly.GetExecutingAssembly().GetName().Version.Build.ToString();

        // Community SPT 4.0.13 freeze build — pins TheDude1134 mirrored releases (never project-fika /latest).
        public static readonly string VersionString = $"Fika Installer v{_versionMajor}.{_versionMinor}.{_versionBuild}-community-4013";
        public static readonly string CurrentDir = Directory.GetCurrentDirectory();
        public static readonly string TempDir = Path.Combine(CurrentDir, "FikaInstallerTemp");

        public static string FikaCorePath(string installDir)
        {
            return Path.Combine(installDir, @"BepInEx\plugins\Fika\Fika.Core.dll");
        }
        public static string FikaHeadlessPath(string installDir)
        {
            return Path.Combine(installDir, @"BepInEx\plugins\Fika\Fika.Headless.dll");
        }
    }

    public static class FikaReleaseLists
    {
        private static readonly FikaRelease _fikaCoreRelease = new("Fika.Release", "https://api.github.com/repos/TheDude1134/Fika-Plugin/releases/tags/v2.3.9");
        private static readonly FikaRelease _fikaHeadlessRelease = new("Fika.Headless", "https://api.github.com/repos/TheDude1134/Fika-Headless/releases/tags/v1.4.15");
        private static readonly FikaRelease _fikaServerRelease = new("Fika.Server", "https://api.github.com/repos/TheDude1134/Fika-Server-CSharp/releases/tags/v2.3.5");
        private static readonly FikaRelease _fikaHeadlessManagerRelease = new("Fika.Headless.Manager", "https://api.github.com/repos/TheDude1134/Fika-Headless-Manager/releases/tags/v1.4.0");

        public static readonly List<FikaRelease> StandardFika =
        [
            _fikaCoreRelease,
            _fikaServerRelease
        ];

        public static readonly List<FikaRelease> HeadlessFika =
        [
            _fikaCoreRelease,
            _fikaHeadlessRelease,
            _fikaHeadlessManagerRelease
        ];
    }

    public static class SptConstants
    {
        public static readonly string ServerExeName = "SPT.Server.exe";
        public static readonly string LauncherExeName = "SPT.Launcher.exe";
    }

    public static class EftConstants
    {
        public static readonly string GameExeName = "EscapeFromTarkov.exe";
    }
}