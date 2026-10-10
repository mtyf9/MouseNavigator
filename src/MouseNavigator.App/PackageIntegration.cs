using System.Runtime.InteropServices;
using Microsoft.Windows.AppLifecycle;
namespace MouseNavigator.App;

internal static class PackageIntegration
{
    internal const string StartupTaskId="MouseNavigatorStartup";
    internal static bool HasIdentity
    {
        get { uint length=0;var result=GetCurrentPackageFullName(ref length,0);return result is 0 or 122; }
    }
    internal static bool IsBackgroundStartup=>Environment.GetCommandLineArgs().Contains("--startup")
        ||(HasIdentity&&AppInstance.GetCurrent().GetActivatedEventArgs().Kind==ExtendedActivationKind.StartupTask);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
    private static extern int GetCurrentPackageFullName(ref uint length,nint packageFullName);
}
