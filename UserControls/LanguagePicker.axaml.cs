using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BB_Fog_Gate_Randomizer.Localization;
using BB_Fog_Gate_Randomizer.Util;
using SoulsFormats.Kuon;

namespace BB_Fog_Gate_Randomizer.UserControls;

public partial class LanguagePicker : UserControl
{
    private Dictionary<string, string> _languages;
    public LanguagePicker()
    {
        InitializeComponent();
        _languages = new Dictionary<string, string>();
        foreach (var curPath in Directory.EnumerateFiles("./Assets/lang"))
        {
            string langCode = Path.GetFileNameWithoutExtension(curPath);
            Console.WriteLine("Processing lang code: " + langCode);
            CultureInfo cultureInfo = CultureInfo.GetCultureInfo(langCode);
            
            LanguagesBox.Items.Add(cultureInfo.DisplayName);
            _languages.Add(cultureInfo.DisplayName, langCode);

        }

        CultureInfo selectedCulture = new CultureInfo(StringProvider.SelectedLanguage ?? "en");
        LanguagesBox.SelectedItem = selectedCulture.DisplayName;

        LanguagesBox.SelectionChanged += async (sender, args) =>
        {
            string item = LanguagesBox.SelectedItem as string;
            StringProvider.SetLanguage(_languages[item]);
            bool restart = await UiUtil.ShowQuestionBox(StringProvider.Strings.LanguageChangeRestartQuestion);
            if (restart == false) return;
            
            AppUtil.RestartApp();
        };
    }
}