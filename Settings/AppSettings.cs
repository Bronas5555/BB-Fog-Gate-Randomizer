namespace BB_Fog_Gate_Randomizer.Settings;

public class AppSettings
{
    public string WinePrefixPath;
    public string GeneratedModLocation;
    public string Language = "en";

    public AppSettings(string winePrefixPath, string generatedModLocation, string language)
    {
        WinePrefixPath = winePrefixPath;
        GeneratedModLocation = generatedModLocation;
        Language = language;
    }

    public AppSettings()
    {
        WinePrefixPath = "";
        GeneratedModLocation = "./Fog Gate Randomizer/";
    }
    
}