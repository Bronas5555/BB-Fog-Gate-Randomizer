using System;
using System.IO;
using BB_Fog_Gate_Randomizer.Settings;

namespace BB_Fog_Gate_Randomizer.Util;

public class ModBuilder
{
    public static void CopyModdedMapFilesToModFolder()
    {
        string sourceDir = "./Assets/Mod/dvdroot_ps4/map";
        string modLocation = SettingsManager.GetModLocationPath();
        string destinationDir = Path.Join(modLocation, "/Fog Gate Randomizer/dvdroot_ps4/map");
        FileUtil.CopyDirectory(sourceDir, destinationDir);
    }

    public static void DeleteCreatedModFiles()
    {
        string modLocation = SettingsManager.GetModLocationPath();
        Console.WriteLine("Deleting");
        if (Directory.Exists(modLocation))
        {
            if (Directory.Exists(Path.Join(modLocation, "Fog Gate Randomizer")))
            {
                Directory.Delete(Path.Join(modLocation, "Fog Gate Randomizer"), true);
            }
        }
        else
        {
            Directory.CreateDirectory(Path.Join(modLocation, "Fog Gate Randomizer"));
        }
    }
}