using Avalonia.Controls;
using BB_Fog_Gate_Randomizer.Localization;

namespace BB_Fog_Gate_Randomizer.UserControls;

public partial class RandomizerSettings : UserControl
{
    public static RandomizerSettings Instance;
    public RandomizerSettings()
    {
        InitializeComponent();
        Instance = this;
        
        LoadStrings();
    }

    private void LoadStrings()
    {
        GateSelectionAll.Content = StringProvider.Strings.GatePresetAllGates;
        GateSelectionDlcExcluded.Content = StringProvider.Strings.GatePresetAllGatesDlcExcluded;
        GatePresetLabel.Text = StringProvider.Strings.GatePresetLabel;
        
        AllowBossFightEscapeLabel.Text = StringProvider.Strings.AllowBossFightEscapeLabel;
        ScaleBossesLabel.Text = StringProvider.Strings.ScaleBossesLabel;
        ScaleSoulsLabel.Text = StringProvider.Strings.ScaleBossSoulsLabel;
        
        ScalingDifficultyEasy.Content = StringProvider.Strings.ScalingDifficultyEasy;
        ScalingDifficultyNormal.Content = StringProvider.Strings.ScalingDifficultyNormal;
        ScalingDifficultyHard.Content = StringProvider.Strings.ScalingDifficultyHard;
        ScalingDifficultyLabel.Text = StringProvider.Strings.ScalingDifficultyLabel;
        
        WinConditionsHeading.Text = StringProvider.Strings.WinConditionsHeading;
        WinConditionWetNurse.Content = StringProvider.Strings.WinConditionDefeatWetNurse;
        WinConditionAllBosses.Content = StringProvider.Strings.WinConditionDefeatAllBosses;
        WinConditionRequired.Content = StringProvider.Strings.WinConditionDefeatAllRequiredBosses;
        WinConditionLabel.Text = StringProvider.Strings.WinConditionLabel;
        
        //Tooltips
        ToolTip.SetTip(GatePresetLabel, StringProvider.Strings.GatePresetLabelToolTip);
        ToolTip.SetTip(AllowBossFightEscapeLabel, StringProvider.Strings.AllowBossFightEscapeLabelToolTip);
        ToolTip.SetTip(ScaleBossesLabel, StringProvider.Strings.ScaleBossesLabelToolTip);
        ToolTip.SetTip(ScaleSoulsLabel, StringProvider.Strings.ScaleSoulsLabelToolTip);
        ToolTip.SetTip(ScalingDifficultyEasy, StringProvider.Strings.ScalingDifficultyEasyToolTip);
        ToolTip.SetTip(ScalingDifficultyNormal, StringProvider.Strings.ScalingDifficultyNormalToolTip);
        ToolTip.SetTip(ScalingDifficultyHard, StringProvider.Strings.ScalingDifficultyHardToolTip);
        ToolTip.SetTip(ScalingDifficultyLabel, StringProvider.Strings.ScalingDifficultyLabelToolTip);
        ToolTip.SetTip(WinConditionWetNurse, StringProvider.Strings.WinConditionWetNurseToolTip);
        ToolTip.SetTip(WinConditionAllBosses, StringProvider.Strings.WinConditionAllBossesToolTip);
        ToolTip.SetTip(WinConditionRequired, StringProvider.Strings.WinConditionRequiredToolTip);
        ToolTip.SetTip(WinConditionLabel, StringProvider.Strings.WinConditionLabelToolTip);
    }
}