using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.AppEnvironment;
using BB_Fog_Gate_Randomizer.DarkScript3API;
using BB_Fog_Gate_Randomizer.Localization;
using BB_Fog_Gate_Randomizer.Settings;


namespace BB_Fog_Gate_Randomizer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();


        Title = StringProvider.Strings.ApplicationName;

        //FogGates.SetupWalkNeighbours();
        
        //RandomizerBenchmark.StartBenchmark();
        
        FolderStructure.EnsureAppEnvironment();
        DarkScript3.LoadWinePrefixPath();
        SettingsManager.Load();
    }
}