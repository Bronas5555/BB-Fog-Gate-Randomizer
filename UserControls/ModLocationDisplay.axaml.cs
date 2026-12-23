using System.IO;
using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.Localization;
using BB_Fog_Gate_Randomizer.Settings;

namespace BB_Fog_Gate_Randomizer.UserControls;

public partial class ModLocationDisplay : UserControl
{
    public static ModLocationDisplay Instance;
    public ModLocationDisplay()
    {
        InitializeComponent();
        Instance = this;
        SetModLocationDisplay(SettingsManager.GetModLocationPath());
    }

    public void SetModLocationDisplay(string location)
    {
        ModLocationBlock.Text = 
            StringProvider.Strings.ModFileLocationLabel + "\n" + Path.Join(location, "Fog Gate Randomizer");
    }
}