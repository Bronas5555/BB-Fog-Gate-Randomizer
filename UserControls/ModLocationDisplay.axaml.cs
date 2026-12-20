using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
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
        ModLocationBlock.Text = "Saving Generated Mod Files to:\n" + Path.Join(location, "Fog Gate Randomizer");
    }
}