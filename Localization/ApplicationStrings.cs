namespace BB_Fog_Gate_Randomizer.Localization;


public class ApplicationStrings
{
    public string ApplicationName = "BB Fog Gate Randomizer";
    
    public string GatePresetAllGates = "All Gates";
    public string GatePresetAllGatesDlcExcluded =  "All Gates (DLC Excluded)";
    public string GatePresetLabel = "Gates";
    
    public string AllowBossFightEscapeLabel = "Allow Boss Fight Escape";
    public string ScaleBossesLabel =  "Scale Bosses";
    public string ScaleBossSoulsLabel = "Scale Blood Echoes";
    
    public string ScalingDifficultyEasy = "Easy";
    public string ScalingDifficultyNormal = "Normal";
    public string ScalingDifficultyHard = "Hard";

    public string ScalingDifficultyLabel = "Scaling Difficulty";

    public string WinConditionsHeading = "--- Win Conditions ---";
    public string WinConditionDefeatWetNurse = "Defeat Margo's Wet Nurse";
    public string WinConditionDefeatAllBosses =  "Defeat All Bosses";
    public string WinConditionDefeatAllRequiredBosses =  "Defeat All Required Bosses";
    public string WinConditionLabel = "Win Condition";

    public string ModLocationButton = "Mod Location";
    public string WinePrefixButton = "Wine Prefix";
    public string TrackerButton = "Tracker";
    public string SpoilerLogsButton = "Spoiler Logs";

    public string PresetFolderButton = "Preset Folder";
    public string DeletePresetButton = "Delete Preset";
    public string SavePresetButton = "Save Preset";
    public string LoadPresetButton = "Load Preset";

    public string SeedLabel =  "Seed";
    public string RandomizeButton = "Randomize";
    public string GenerateSeedButton =  "Generate new Seed";
    public string OpenGeneratedModFolderButton = "Open Generated Mod Folder";

    public string ModFileLocationLabel = "Saving Generated Mod Files to:";

    public string LanguageChangeRestartQuestion = "To change the language, the application needs to restart. Restart now?";

    public string Cancel = "Cancel";
    public string Ok = "Ok";
    
    //---------------------
    //Tooltips
    //---------------------

    public string GatePresetLabelToolTip = 
        "Which gates should be Randomized";
    public string AllowBossFightEscapeLabelToolTip =
        "If enabled doesn't require killing  the boss to use gates inside its arena.";
    public string ScaleBossesLabelToolTip =
        "If Enemy and Boss Damage / HP should be adjusted based on distance from spawn.";
    public string ScaleSoulsLabelToolTip = 
        "If Dropped Blood Echoes should be adjusted based on the enemies / bosses scaling.";
    public string ScalingDifficultyEasyToolTip =
        "Halfs the Bosses base HP and Damage used in scaled HP / Damage calculations.";
    public string ScalingDifficultyNormalToolTip = 
        "Uses the Bosses base HP and Damage for scaling.";
    public string ScalingDifficultyHardToolTip =
        "Doubles the Bosses base HP and Damage used in scaled HP / Damage calculations.";
    public string ScalingDifficultyLabelToolTip =
        "The difficulty of Scaling. Controlls the amount of Damage Bosses deal and how much HP they have.";
    public string WinConditionWetNurseToolTip =
        "Require Defeating Margo's Wet Nurse, in order to access the final Boss.";
    public string WinConditionAllBossesToolTip = 
        "Require Defeating all Bosses, in order to access the final Boss.";
    public string WinConditionRequiredToolTip =
        "Require Defeating all Bosses, that are mandatory in the normal Game, in order to access the final Boss.";
    public string WinConditionLabelToolTip =
        "Which Condition the player has to fulfill, in order to be able to fight the final Boss.";

    public string ModLocationButtonToolTip = 
        "Choose where the Randomizer puts the generated Mod Files.";
    public string WinePrefixButtonToolTip = 
        "Choose which wine prefix to use by selecting its folder.";
    public string TrackerButtonToolTip =
        "Launches the Live Tracker. It tells you where you can go from your current position. Has to be controlled manually.";
    public string SpoilerLogsButtonToolTip = 
        "Opens the Folder containing the Spoiler Logs.";
    public string SeedTextBoxToolTip =
        "The Randomizer's Seed. The same seed, with the same settings will produce the same result.";
    public string HideSeedButtonToolTip = 
        "Shows / Hides the Seed, to prevent spoilers";
    public string RandomizeButtonToolTip = 
        "Generate the Randomized Mod Files based on the current settings.";
    public string GenerateNewSeedButtonToolTip = 
        "Generates a new Seed based on the system's clock";
    public string OpenModFolderButtonToolTip =
        "Opens the Folder with the Mod. Use this in your Mod Manager AFTER pressing Randomize.";
    
}