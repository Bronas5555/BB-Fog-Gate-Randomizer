using System;
using System.IO;
using System.Text.Json;
using BB_Fog_Gate_Randomizer.UserControls;
using SoulsFormats;

namespace BB_Fog_Gate_Randomizer.Settings;

public class SettingsManager
{
    private static AppSettings _settings = new();
    
    public static void Save()
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            IncludeFields = true,
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(_settings, options);
        
        File.WriteAllText("./settings.json", jsonString);
    }

    public static void Load()
    {
        if (!File.Exists("./settings.json"))
        {
            Console.WriteLine("Settings doen't exists");
            return;
        }
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            IncludeFields = true,
            WriteIndented = true
        };
        string jsonString = File.ReadAllText("./settings.json");
        AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(jsonString, options);
        if (settings == null)
        {
            Console.WriteLine("Couldn't deserialize");
            return;
        }
        _settings = settings;
        if(ModLocationDisplay.Instance != null) ModLocationDisplay.Instance.SetModLocationDisplay(_settings.GeneratedModLocation);
    }
    
    public static string GetWinePrefixPath()
    {
        Load();
        return _settings.WinePrefixPath;
    }
    public static void SetWinePrefixPath(string path)
    {
        _settings.WinePrefixPath = path;
        Save();
    }

    public static string GetModLocationPath()
    {
        Load();
        return _settings.GeneratedModLocation;
    }
    public static void SetGeneratedModLocationPath(string path)
    {
        _settings.GeneratedModLocation = path;
        Save();
    }
    
    public static string GetLanguage()
    {
        Load();
        return _settings.Language;
    }
    public static void SetLanguage(string lang)
    {
        _settings.Language = lang;
        Save();
    }
}