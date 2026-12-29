using System.Reflection;
using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.AppEnvironment;
using BB_Fog_Gate_Randomizer.DarkScript3API;
using BB_Fog_Gate_Randomizer.Localization;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling;
using BB_Fog_Gate_Randomizer.Settings;


namespace BB_Fog_Gate_Randomizer;

public partial class MainWindow : Window
{
    public static MainWindow Instance { get; private set; }
    public MainWindow()
    {
        InitializeComponent();

        Instance = this;

        string version = Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "Unknown Version";

        Title = StringProvider.Strings.ApplicationName + " v" + version;

        //FogGates.SetupWalkNeighbours();
        
        //RandomizerBenchmark.StartBenchmark();
        
        FolderStructure.EnsureAppEnvironment();
        DarkScript3.LoadWinePrefixPath();
        SettingsManager.Load();
    }
}