using System;
using System.Diagnostics;
using System.IO;
using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.UserControls;
using BB_Fog_Gate_Randomizer.Util;

namespace BB_Fog_Gate_Randomizer.AppEnvironment;

public class FolderStructure
{
    public static bool HasDarkScriptBinary = false;
    public static void EnsureAppEnvironment()
    {
        if(!Directory.Exists("./binarys")) 
            Directory.CreateDirectory("./binarys");
        if (!File.Exists("./binarys/DarkScript3.exe"))
        {
            UiUtil.ShowMessageBoxAsync(
                TopLevel.GetTopLevel(RandomizerControllBar.Instance) as Window, 
                "DarkScript3.exe not found in the binarys Directory. The Randomizer needs this File to function. Download and extract it and all its accompanying Files to the binarys Directory in the Randomizer Application Directory.");
        }
        else
        {
            HasDarkScriptBinary = true;
        }

        if (OperatingSystem.IsLinux())
        {
            if (!IsWineAvailable())
            {
                UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(RandomizerControllBar.Instance) as Window,
                    "Your system doesn't have wine installed or it is not in your path. Make sure running \"wine --version\" in your terminal works, without specifying the wine path explicitly.");
            }
            else
            {
                Console.WriteLine("Wine executable is available in Path");
            }
        }
        else
        {
            Console.WriteLine("OS is Windows");
        }
    }

    public static bool IsWineAvailable()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "wine",
                Arguments = "--version",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);

            if (process == null)
                return false;

            process.WaitForExit(3000);

            if (!process.HasExited)
            {
                process.Kill();
                return false;
            }

            return process.ExitCode == 0;
        }
        catch
        {
            // Wine executable not found or could not be started.
            return false;
        }
    }
}