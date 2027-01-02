using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using BB_Fog_Gate_Randomizer.AppEnvironment;
using BB_Fog_Gate_Randomizer.DarkScript3API;
using BB_Fog_Gate_Randomizer.Emevd;
using BB_Fog_Gate_Randomizer.Localization;
using BB_Fog_Gate_Randomizer.Presets;
using BB_Fog_Gate_Randomizer.Randomizer;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling;
using BB_Fog_Gate_Randomizer.Randomizer.Util;
using BB_Fog_Gate_Randomizer.Settings;
using BB_Fog_Gate_Randomizer.Util;
using BB_Fog_Gate_Randomizer.Windows;

namespace BB_Fog_Gate_Randomizer.UserControls;

public partial class RandomizerControllBar : UserControl
{
    public static RandomizerControllBar Instance;
    private List<RandomizerSaveSettings> _saveSettings;
    public RandomizerControllBar()
    {
        InitializeComponent();

        LoadStrings();
        
        Instance = this;
        _saveSettings = new List<RandomizerSaveSettings>();
        
        RandomizeButton.Click += RandomizeButton_Click;
        GenerateNewSeedButton.Click += GenerateNewSeedButton_Click;
        OpenModFolderButton.Click += OpenModFolderButton_Click;
        SpoilerLogsButton.Click += SpoilerLogsButton_Click;
        HideSeedButton.Click += HideSeedButton_Click;
        TrackerButton.Click += TrackerButton_Click;
        SavePresetButton.Click += SavePresetButton_Click;
        LoadPresetButton.Click += LoadPresetButton_Click;
        DeletePresetButton.Click += DeletePresetButton_Click;
        PresetFolderButton.Click += PresetFolderButton_Click;
        WinePrefixButton.Click += WinePrefixButton_Click;
        ModLocationButton.Click += ModLocationButton_Click;
            
        ReloadPresets();

        if (OperatingSystem.IsWindows())
        {
            WinePrefixButton.IsVisible = false;
        }
    }

    private void LoadStrings()
    {
        ModLocationLabel.Text = StringProvider.Strings.ModLocationButton;
        WinePrefixLabel.Text = StringProvider.Strings.WinePrefixButton;
        TrackerButton.Content = StringProvider.Strings.TrackerButton;
        SpoilerLogLabel.Text = StringProvider.Strings.SpoilerLogsButton;
        
        PresetFolderButton.Content = StringProvider.Strings.PresetFolderButton;
        DeletePresetButton.Content = StringProvider.Strings.DeletePresetButton;
        SavePresetButton.Content = StringProvider.Strings.SavePresetButton;
        LoadPresetButton.Content = StringProvider.Strings.LoadPresetButton;

        SeedTextBox.PlaceholderText = StringProvider.Strings.SeedLabel;
        RandomizeLabel.Text = StringProvider.Strings.RandomizeButton;
        GenerateSeedLabel.Text = StringProvider.Strings.GenerateSeedButton;
        OpenModFolderButton.Content = StringProvider.Strings.OpenGeneratedModFolderButton;
        
        //ToolTips
        ToolTip.SetTip(ModLocationButton, StringProvider.Strings.ModLocationButtonToolTip);
        ToolTip.SetTip(WinePrefixButton, StringProvider.Strings.WinePrefixButtonToolTip);
        ToolTip.SetTip(TrackerButton, StringProvider.Strings.TrackerButtonToolTip);
        ToolTip.SetTip(SpoilerLogsButton, StringProvider.Strings.SpoilerLogsButtonToolTip);
        ToolTip.SetTip(SeedTextBox, StringProvider.Strings.SeedTextBoxToolTip);
        ToolTip.SetTip(HideSeedButton, StringProvider.Strings.HideSeedButtonToolTip);
        ToolTip.SetTip(RandomizeButton, StringProvider.Strings.RandomizeButtonToolTip);
        ToolTip.SetTip(GenerateNewSeedButton, StringProvider.Strings.GenerateNewSeedButtonToolTip);
        ToolTip.SetTip(OpenModFolderButton, StringProvider.Strings.OpenModFolderButtonToolTip);
    }
    

    private async void ModLocationButton_Click(object? sender, RoutedEventArgs e)
    {
        var storage = (TopLevel.GetTopLevel(this) as Window).StorageProvider;
        if(!storage.CanPickFolder)
        {
            await UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(this) as Window, "Can't pick folder on this Platform");
            return;
        }
        IReadOnlyList<IStorageFolder> list = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Choose Mod Folder",
            SuggestedStartLocation = await storage.TryGetFolderFromPathAsync("~/"),
            AllowMultiple = false,
        });
        if (list.Count == 0) return;
        
        SettingsManager.SetGeneratedModLocationPath(list[0].Path.AbsolutePath);
        UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(this) as Window, 
            "Generated Mod Files will now be put in: " +  list[0].Path.AbsolutePath);
    }

    private async void WinePrefixButton_Click(object? sender, RoutedEventArgs e)
    {
        var storage = (TopLevel.GetTopLevel(this) as Window).StorageProvider;
        if(!storage.CanPickFolder)
        {
            await UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(this) as Window, "Can't pick folder on this Platform");
            return;
        }

        IReadOnlyList<IStorageFolder> list = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Choose Wine Prefix Folder",
            SuggestedStartLocation = await storage.TryGetFolderFromPathAsync("~/"),
            AllowMultiple = false,
        });
        if (list.Count == 0) return;
        Console.WriteLine(list[0].Path.AbsolutePath);
        //DarkScript3.SetWinePrefixPath(list[0].Path.AbsolutePath);
        SettingsManager.SetWinePrefixPath(list[0].Path.AbsolutePath);
        UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(this) as Window,
            "Active Wine Prefix is now: " + list[0].Path.AbsolutePath);
    }

    private void PresetFolderButton_Click(object? sender, RoutedEventArgs e)
    {
        PresetManager.OpenPresetFolder();
    }

    private void DeletePresetButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_saveSettings.Count == 0 || PresetComboBox.SelectedIndex == -1) return;
        PresetManager.DeletePreset(_saveSettings[PresetComboBox.SelectedIndex]);
        PresetComboBox.SelectedIndex = -1;
        PresetNameTextBox.Text = "";
        ReloadPresets();
    }

    private void LoadPresetButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_saveSettings.Count == 0 || PresetComboBox.SelectedIndex == -1) return;
        PresetNameTextBox.Text = _saveSettings[PresetComboBox.SelectedIndex].PresetName;
        PresetManager.LoadPreset(_saveSettings[PresetComboBox.SelectedIndex]);
    }

    private void ReloadPresets()
    {
        _saveSettings = PresetManager.GetPresets();

        PresetComboBox.Items.Clear();
        foreach (var settings in _saveSettings)
        {
            PresetComboBox.Items.Add(settings.PresetName);
        }
    }

    private void SavePresetButton_Click(object? sender, RoutedEventArgs e)
    {
        if (!PresetManager.SaveCurrentSettingsToPreset(PresetNameTextBox.Text))
        {
            Console.WriteLine("Saving preset failed");
        }
        ReloadPresets();
    }

    private void TrackerButton_Click(object? sender, RoutedEventArgs e)
    {
        if (Tracker.Instance != null)
        {
            Tracker.Instance.Show();
        }
        else
        {
            Tracker trackerWindow = new Tracker();
            trackerWindow.Show();
        }
    }

    private void HideSeedButton_Click(object? sender, RoutedEventArgs e)
    {
        if (SeedTextBox.RevealPassword)
        {
            SeedTextBox.RevealPassword = false;
            HideSeedButtonLabel.Text = "H";
        }
        else
        {
            SeedTextBox.RevealPassword = true;
            HideSeedButtonLabel.Text = "S";
        }
    }

    private void SpoilerLogsButton_Click(object? sender, RoutedEventArgs e)
    {
        FileUtil.OpenDirectoryInFileManager("./Spoiler Logs");
    }

    private void OpenModFolderButton_Click(object? sender, RoutedEventArgs e)
    {
        FileUtil.OpenDirectoryInFileManager(SettingsManager.GetModLocationPath());
    }

    private void RandomizeButton_Click(object? sender, RoutedEventArgs e)
    {
        FolderStructure.EnsureAppEnvironment();
        if (!FolderStructure.HasDarkScriptBinary) return;
        
        if (!ValidateSeedInput())
        {
            UiUtil.ShowMessageBoxAsync(TopLevel.GetTopLevel(this) as Window, "Invalid Seed");
            return;
        }

        RandomizerProgressWindow progressWindow = new RandomizerProgressWindow();
        progressWindow.ShowDialog(TopLevel.GetTopLevel(this) as Window);
        try
        {
            _ = RandomizeAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        
    }

    private void GenerateNewSeedButton_Click(object? sender, RoutedEventArgs e)
    {
        Random rnd = new Random();
        SeedTextBox.Text = rnd.Next(int.MinValue, int.MaxValue).ToString();
    }

    private async Task RandomizeAsync()
    {
        RandomizerProgressWindow.AllowContinue(false);
        RandomizerProgressWindow.Clear();
        
        //Deleting Old Mod File Output
        ModBuilder.DeleteCreatedModFiles();
        
        //Making Sure al EMEVD Event Files are decompiled
        RandomizerProgressWindow.AddLogLine("Decompiling Game Files");
        await DarkScript3.BatchDecompileAsync("./Assets/Mod/dvdroot_ps4/event", "./WorkingDirectory");
        
        RandomizerProgressWindow.AddLogLine("Randomizing World");

        List<FogGate> gates;
        switch (RandomizerSettings.Instance.GatesComboBox.SelectedIndex)
        {
            case 0: gates = GatePresets.AllFogGates; break;
            case 1: gates = GatePresets.AllFogGatesNoDlc; break;
            case 2: gates = GatePresets.BossGatesOnly; break;
            case 3: gates = GatePresets.BossGatesOnlyNoDlc; break;
            default: throw new ArgumentOutOfRangeException();
        }
        FogGates.SetupWalkNeighbours(RandomizerSettings.Instance.GatesComboBox.SelectedIndex);
        
        FogRandomizer2? randomizer = new FogRandomizer2(
            int.Parse(SeedTextBox.Text),
            gates,
            FogGates.GateAfterIosefkasClinicToClinic); //TODO: Implement different gate presets' start gates
        
        //randomizer = RandomizeEnsureCompletability(randomizer);
        int unusedGates = randomizer.Randomize();
        
        RandomizerProgressWindow.AddLogLine("Writing Events");
        randomizer.WriteToEmevd();
        Console.WriteLine("Warps written");
        try
        {
            EmevdHelper.WriteWinCondition(RandomizerSettings.Instance.WinConditionBox.SelectedIndex);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        Console.WriteLine("Events processed");
        if (RandomizerSettings.Instance.ScaleCheckBox.IsChecked.Value)
        {
            RandomizerProgressWindow.AddLogLine("Scaling Bosses");
            //GameScaler scaler = new GameScaler(randomizer.GetStartGate());
            GameScaler2 scaler = new GameScaler2(
                randomizer.GetStartGate(), 
                RandomizerSettings.Instance.ScaleSoulsCheckbox.IsChecked.Value);
            try
            {
                scaler.Scale();
                scaler.SaveParams();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            
        }
        
        RandomizerProgressWindow.AddLogLine("Recompiling Game Files");
        string modLocation = SettingsManager.GetModLocationPath();
        await DarkScript3.BatchRecompileAsync("./WorkingDirectory", Path.Join(modLocation, "/Fog Gate Randomizer/dvdroot_ps4/event"));
        
        RandomizerProgressWindow.AddLogLine("Copying Map Files");
        //Copies modified Map Files to mod output folder
        ModBuilder.CopyModdedMapFilesToModFolder();
        
        RandomizerProgressWindow.AddLogLine("Creating Spoiler Log");
        try
        {
            string spoilerLog = SpoilerLogBuilder.CreateSpoilerLogString(randomizer, int.Parse(SeedTextBox.Text));
            Console.WriteLine(spoilerLog);
            SpoilerLogBuilder.SaveSpoilerLog(spoilerLog);
            VisualGraphBuilder.GenerateGraph(randomizer.GetStartGate());
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        RandomizerProgressWindow.AddLogLine("Finished");
        RandomizerProgressWindow.AllowContinue(true);
        
        Console.WriteLine(PlayerSimulation.IsValid(FogGates.GateAfterIosefkasClinicToClinic));
        Console.WriteLine("Unused Gates: " + unusedGates);
    }

    private FogRandomizer2? RandomizeEnsureCompletability(FogRandomizer2 startRandomizer)
    {
        FogRandomizer2 currentRando =  startRandomizer;
        int j = 0;
        for (int i = 0; i < 1024; i++)
        {
            Console.WriteLine("[Randomizer] Randomizing Try: " + i);
            int unusedGateCount = currentRando.Randomize();
            if (unusedGateCount == 0)
            {
                j = i;
                break;
            }
            Random rnd = new Random(currentRando.GetSeed());
            currentRando = new FogRandomizer2(
                rnd.Next(int.MinValue, int.MaxValue), 
                currentRando.GetGates(),
                currentRando.GetStartGate());
            Console.WriteLine("[Randomizer] Randomization failed. " + unusedGateCount + " unused gates");
            Console.WriteLine("[Randomizer] New Try with Seed: " + currentRando.GetSeed());
            if(i == 1023)
            {
                Console.WriteLine("Failure");
                //return null;
            }
        }
        Console.WriteLine("Randomized Completable with " + j + " trys");

        return currentRando;
    }
    
    private bool ValidateSeedInput()
    {
        string? text = SeedTextBox.Text;
        return !string.IsNullOrEmpty(text) && text.All(c => char.IsDigit(c) || c == '-');
    }
}