using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.Settings;
using BB_Fog_Gate_Randomizer.UserControls;
using BB_Fog_Gate_Randomizer.Util;

namespace BB_Fog_Gate_Randomizer.Localization;

public static class StringProvider
{
    private static bool isLoaded = false;
    public static string? SelectedLanguage;
    public static ApplicationStrings Strings
    {
        get
        {
            EnsureLoaded();
            return field;
        }
        private set;
    } = new();
    
    private static void EnsureLoaded()
    {
        if (isLoaded) return;

        SelectedLanguage = SettingsManager.GetLanguage();
        
        string languageCode;
        if (SelectedLanguage == null)
        {
            languageCode = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
        }
        else
        {
            languageCode = SelectedLanguage;
        }
        
        Console.WriteLine("Loading language " + languageCode);

        string languageFileName = languageCode + ".json";
        string languageFilePath = "./Assets/lang/" + languageFileName;

        if (!File.Exists(languageFilePath))
        {
            Console.WriteLine("Language file " + languageFilePath + " does not exist.");
            UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(RandomizerControllBar.Instance) as Window,
                "Language " + languageCode + " is not supported. Using English instead.");
        }
        else
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                IncludeFields = true,
                WriteIndented = true
            };
            string loadedJsonString = File.ReadAllText(languageFilePath);
            ApplicationStrings? loadedStrings = JsonSerializer.Deserialize<ApplicationStrings>(loadedJsonString, options);
            if (loadedStrings == null)
            {
                Console.WriteLine("Error deserializing language file " + languageFilePath);
                UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(RandomizerControllBar.Instance) as Window,
                    "Error loading language " + languageCode + ". Using English instead.");
                return;
            }
            Console.WriteLine(loadedStrings.ApplicationName);
            Strings = loadedStrings;
        }
        isLoaded = true;
    }

    public static void SetLanguage(string languageCode)
    {
        SettingsManager.SetLanguage(languageCode);
    }
}