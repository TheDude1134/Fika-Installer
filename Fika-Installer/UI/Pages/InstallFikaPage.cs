using Fika_Installer.Spt;
using Fika_Installer.Utils;

namespace Fika_Installer.UI.Pages;

public partial class PageFunctions
{
    public static void InstallFika(string installDir)
    {
        Logger.Log("Installing Fika...");

        var fikaDetected = File.Exists(Installer.FikaCorePath(installDir));

        if (fikaDetected)
        {
            Logger.Error("Fika is already installed.", true);
            return;
        }

        var isSptInstalled = SptUtils.IsSptInstalled(installDir);
        var isSptFolderDetected = SptUtils.IsSptFolderDetected(installDir);

        if (!isSptInstalled && !isSptFolderDetected)
        {
            Logger.Error("SPT not found. Please place Fika-Installer inside your SPT directory.", true);
            return;
        }

        SptInstaller sptInstaller = new(installDir);

        // Community SPTInstaller already extracted a complete SPT 4.1 tree. Re-applying
        // launcher .delta patches + EFT cleanup on that tree corrupts vanilla boot.
        if (isSptInstalled)
        {
            Logger.Log("SPT already installed; skipping launcher re-patch and EFT cleanup.");
            if (!sptInstaller.GenerateSptShortcuts(installDir))
            {
                Logger.Warning("Could not refresh SPT shortcuts.");
            }
        }
        else if (!sptInstaller.InstallSptRequirements(installDir))
        {
            Logger.Error("Failed to install SPT requirements.", true);
            return;
        }

        FikaInstaller fikaInstaller = new(installDir);

        if (!fikaInstaller.InstallReleaseList(FikaReleaseLists.StandardFika))
        {
            Logger.Error("Installer failed.");
            return;
        }

        FwUtils.CreateFirewallRules(installDir);

        Logger.Success("Fika installed successfully!", true);
    }
}

public class InstallFikaPage(string installDir) : Page
{
    public override void OnShow()
    {
        PageFunctions.InstallFika(installDir);
    }
}
