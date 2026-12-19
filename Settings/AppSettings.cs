namespace BB_Fog_Gate_Randomizer.Settings;

public class AppSettings
{
    public string WinePrefixPath;
    public string GeneratedModLocation;

    public AppSettings(string winePrefixPath, string generatedModLocation)
    {
        WinePrefixPath = winePrefixPath;
        GeneratedModLocation = generatedModLocation;
    }

    public AppSettings()
    {
        WinePrefixPath = "";
        GeneratedModLocation = "./Fog Gate Randomizer/Fog Gate Randomizer/";
    }
    
}