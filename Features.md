# Features
## 1. Randomization Settings
### Gates
- **All Gates**: All available Gates will be Randomized and may be required to finish.
- **All Gates (DLC excluded)**: All Gates, that aren't in the DLC will be Randomized and may be required to finish.
### Allow Boss Fight escape
If checked, Fog Gates inside Boss Arenas can be used, even if the Boss is still alive. If not checked, the Gates only work after the Boss is defeated.

### Scale Enemies / Bosses
If checked, Bosse and Enemy HP and Attack Damage will be changed, depending on how early / late they appear.
### Scale Blood Echoes
If checked, The Blood Echoes dropped by enemies and bosses is adjusted based on their scaling.
### Scaling Difficulty
- **Easy**: Halfs Bosses HP and Attack Damage
- **Normal**: Baseline
- **Hard**: Doubles Bosses HP and Attack Damage

### Win Condition
- **Defeat Margo's Wet Nurse**: Just like in the normal Game, the Gherman fight will be available after Margo's Wet Nurse has been defeated.
- **Defeat All Bosses**: Just like it sounds. The Gherman Fight will be available after all Bosses have been defeated.
- **Defeat all required Bosses**: The Gherman fight will be available after all Bosses, that are mandatory in the normal game have been defeated. Those include: 
	- Father Gascoigne
	- Vicar Amelia
	- Shadows of Yharnam
	- Rom, the Vacuous Spider
	- Micolash, Host of the Nightmare
	- Margo's Wet Nurse

## 2. Randomizer General Settings

### Mod Location
Allows you to choose where the Randomizer outputs generated Mod Files.  Useful for usage with environments, which automatically load mods on startup (e.g. [bbport](https://github.com/Mrsuss60/bloodborne_pc_windows_port)). Everytime randomization, the old files are deleted and replaced with the newly generated ones.
### Wine Prefix [Linux only]
Allows you to specify, which wine prefix to use. Usefull, if you don't wnat to install the .NET dependencies of DarkScript3 in your main wine environment.
### Tracker
A simple tracker, which can be controlled via hotkeys. It will always show all Gates, you are currently able to reach by walking. By pressing [SHIFT] and the corresponding number, you can traverse the gate in the tracker. It will clear itself for the time specified at the bottom (in seconds) and then show all reachable gates from here. At the top (always number 0) is the gate through which you came to the current area.
### Spoiler Logs
Opens the folder containing all text based and graphical Spoiler Logs.
### Preset Folder
Opens the folder containing all your Preset files.
### Presets
Write a name into the text field and save your current settings to a preset file. You select one of your saved presets and load it. Presets save all settings including the seed, which make them suitable for sharing with friends.
### Seed
Here a seed can be specified for the Randomizer to use. The same seed with the same settings will always produce the same randomization result. With the small button to the right, the seed can be hidden. Below the Randomize Button, a Random seed can be generated.
### Randomize
Launches the Randomizer and creates a mod Folder at the location displayed at the bottom of the window using the current settings.
### Open Generated Mod Folder
Opens the folder displayed at the bottom of the window. Here the Randomizer will save the generated Mod Folder.

