using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;
using BB_Fog_Gate_Randomizer.Randomizer.Util;
using BB_Fog_Gate_Randomizer.Settings;
using BB_Fog_Gate_Randomizer.UserControls;
using BB_Fog_Gate_Randomizer.Util;
using HarfBuzzSharp;
using SoulsFormats;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling;

public class GameScaler
{
    private PARAM npcParams;
    private PARAM npcAttackParamsOriginal;
    private PARAM npcAttackParamsNew;
    private PARAM CharaInitParam;
    private BND4 _parambnd;
    private Dictionary<string, PARAM> _parms;
    
    private int maxDepth = 0;

    private FogGate _startGate;
    
    private HashSet<ParamBoss> _scaledBosses;
    private HashSet<ParamNpc> _scaledNpcs;

    private float _difficultyModifier = 1f;

    public GameScaler(FogGate startGate)
    {
        SetupParams();
        maxDepth = TreeUtil.GetDepth(startGate);
        _startGate = startGate;
        _scaledBosses = new HashSet<ParamBoss>();
        _scaledNpcs = new HashSet<ParamNpc>();
    }

    public void ScaleBosses()
    {
        switch (RandomizerSettings.Instance.ScalingDifficultyBox.SelectedIndex)
        {
            case 0: _difficultyModifier = 0.5f; break;
            case 1: _difficultyModifier = 1f; break;
            case 2: _difficultyModifier = 2f; break;
            default: throw new NotImplementedException("Unimplemented Difficulty");
        }
        ScaleBosses(_startGate);
        SaveParam();
    }
    
    private void ScaleBosses(FogGate startGate)
    {
        var queue = new Queue<(FogGate Gate, int Depth)>();
        var visitedGates = new HashSet<FogGate>();

        queue.Enqueue((startGate, 1));

        while (queue.Count > 0)
        {
            var (gate, depth) = queue.Dequeue();

            if (gate?.LinkedFogGate == null) continue;

            var destination = gate.LinkedFogGate;

            // Avoid processing the same destination more than once
            if (!visitedGates.Add(destination)) continue;

            // Scale bosses at the destination
            //if (destination.ParamBosses != null) ScaleGatesBosses(destination.ParamBosses, depth);
            //if(destination.ParamNpcs != null) ScaleGatesNPCs(destination.ParamNpcs, depth);
            
            // Add all gates reachable by walking
            foreach (var neighbour in destination.WalkNeighbours)
            {
                queue.Enqueue((neighbour, depth + 1));
            }
        }
    }

    private void ScaleGatesNPCs(List<ParamNpc> npcs, int depth)
    {
        foreach (ParamNpc npc in npcs)
        {
            if (_scaledNpcs.Contains(npc)) continue;
            
            float percentage = (float)depth / maxDepth;
            
            float scaledPercentage = MathUtil.Remap(percentage, 0, 1, 0.25f, 1);
        
            float treeTier = scaledPercentage * 14;
            float multiplier = treeTier / npc.ScalingTier;

            PARAM.Row row = CharaInitParam[npc.CharacterInitParamId];
            
            byte vigor =              (byte)row["baseVit"].Value;
            byte endurance =          (byte)row["baseEnd"].Value;
            byte strength =           (byte)row["baseStr"].Value;
            byte dexterity =          (byte)row["baseDex"].Value;
            byte intelligence =       (byte)row["baseMag"].Value;
            byte faith =              (byte)row["baseFai"].Value;

            int scaledVigor = (int)Math.Round(vigor * multiplier);
            int scaledEndurance =  (int)Math.Round(endurance * multiplier);
            int scaledStrength =  (int)Math.Round(strength * multiplier);
            int scaledDexterity =  (int)Math.Round(dexterity * multiplier);
            int scaledIntelligence =  (int)Math.Round(intelligence * multiplier);
            int scaledFaith = (int)Math.Round(faith * multiplier);
            
            row["baseVit"].Value = (byte)scaledVigor;
            row["baseEnd"].Value = (byte)scaledEndurance;
            row["baseStr"].Value = (byte)scaledStrength;
            row["baseDex"].Value = (byte)scaledDexterity;
            row["baseMag"].Value = (byte)scaledIntelligence;
            row["baseFai"].Value = (byte)scaledFaith;
            
            Console.WriteLine($"Scaled NPC {row.Name}: " +
                              $"({vigor}, {endurance}, {strength}, {dexterity}, {intelligence}, {faith}) ---> " +
                              $"({scaledVigor}, {scaledEndurance}, {scaledStrength}, {scaledDexterity}, {scaledIntelligence}, {scaledFaith}) " +
                              $"Depth: {depth}/{maxDepth} " +
                              $"Tier: {npc.ScalingTier} --> {treeTier}");
            
            _scaledNpcs.Add(npc);
        }
    }

    private void ScaleGatesBosses(List<ParamBoss> bosses, int depth)
    {
        foreach (ParamBoss boss in bosses)
        {
            if (_scaledBosses.Contains(boss)) continue;

            int newHp = GetScaledBossHp(boss, depth);
            
            WriteBossHp(boss, newHp);
            ScaleBossAttacks(boss, depth);
            
            _scaledBosses.Add(boss);
        }
    }

    private void ScaleBossAttacks(ParamBoss boss, int depth)
    {
        float percentage = (float)depth / maxDepth;

        //float scaledPercentage = MathUtil.SCurveFunction(0.15f, 1, percentage);
        float scaledPercentage = MathUtil.Remap(percentage, 0, 1, 0.075f, 1);
        
        float treeTier = scaledPercentage * 14;
        float multiplier = treeTier / boss.ScalingTier;

        for (int i = 0; i < npcAttackParamsNew.Rows.Count; i++)
        {
            var row = npcAttackParamsNew.Rows[i];

            // Check whether this attack belongs to this boss
            if (!boss.NpcAttackIds.Any(span =>
                    span.isInsideIncludeBounds(row.ID)))
            {
                continue;
            }

            // Retrieve values from the original, untouched PARAM
            var originalRow = npcAttackParamsOriginal.Rows[i];

            ushort atkPhys = (ushort)originalRow["atkPhys"].Value;
            ushort atkMag = (ushort)originalRow["atkMag"].Value;
            ushort atkFire = (ushort)originalRow["atkFire"].Value;
            ushort atkThun = (ushort)originalRow["atkThun"].Value;

            // Calculate scaled damage
            int atkPhysScaled = (int)Math.Ceiling(atkPhys * multiplier);
            int atkMagScaled = (int)Math.Ceiling(atkMag * multiplier);
            int atkFireScaled = (int)Math.Ceiling(atkFire * multiplier);
            int atkThunScaled = (int)Math.Ceiling(atkThun * multiplier);

            // Write to the NEW PARAM
            row["atkPhys"].Value = (ushort)atkPhysScaled;
            row["atkMag"].Value = (ushort)atkMagScaled;
            row["atkFire"].Value = (ushort)atkFireScaled;
            row["atkThun"].Value = (ushort)atkThunScaled;

            Console.WriteLine(
                $"Scaled Attack {row.Name}: " +
                $"{atkPhys}, {atkMag}, {atkFire}, {atkThun} --> " +
                $"{atkPhysScaled}, {atkMagScaled}, " +
                $"{atkFireScaled}, {atkThunScaled} ({multiplier})");
        }
    }

    private int GetScaledBossHp(ParamBoss boss, int depth)
    {
        
        //How far along in tree we are (0 - 1)
        float percentage = (float)depth / maxDepth;
        //Scale with S-curve function
        //float scaledPercentage = MathUtil.SCurveFunction(0.06f, 1, percentage);
        float scaledPercentage = percentage;
        float treeTier = scaledPercentage * 14;

        float multiplier = treeTier / boss.ScalingTier;
        
        int newHp = (int)Math.Round(boss.Hp * multiplier);
        newHp = Math.Max(1, newHp);
        Console.WriteLine($"Writing Boss Hp: {boss.Name} Depth: ({depth} / {maxDepth}) HP: ({boss.Hp} | {newHp})({multiplier}) Tier: ({treeTier}, {boss.ScalingTier})");
        return (int)Math.Round(newHp * _difficultyModifier);
    }
    
    private void SetupParams()
    {
        //Loading paramdefs
        List<PARAMDEF> paramdefs = new List<PARAMDEF>();
        foreach (string path in Directory.GetFiles("./Assets/ParamDefs/", "*.xml"))
        {
            PARAMDEF paramdef = PARAMDEF.XmlDeserialize(path);
            paramdefs.Add(paramdef);
        }

        //Applying Defs to PARAMS
        _parms = new Dictionary<string, PARAM>();
        _parambnd = BND4.Read("./Assets/Mod/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx");

        foreach (BinderFile file in _parambnd.Files)
        {
            string name = file.Name.EndsWith(".param", StringComparison.OrdinalIgnoreCase)
                ? file.Name.Substring(0, file.Name.Length - ".param".Length)
                : file.Name;
            PARAM param = PARAM.Read(file.Bytes);


            if (param.ApplyParamdefCarefully(paramdefs))
            {
                _parms[name] = param;
                Console.WriteLine(name);
            }
        }

        foreach (var pair in _parms)
        {
            Console.WriteLine(pair.Key);
        }

        CharaInitParam = _parms["N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\CharaInitParam"];
        
        string attackParamPath =
            "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\AtkParam_Npc";

        npcParams = _parms[
            "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\NpcParam"
        ];

        // Keep the original PARAM untouched
        npcAttackParamsOriginal = _parms[attackParamPath];

        // Create an independent copy
        npcAttackParamsNew = PARAM.Read(npcAttackParamsOriginal.Write());

        // Reapply the paramdefs because the deserialized PARAM needs them
        if (!npcAttackParamsNew.ApplyParamdefCarefully(paramdefs))
        {
            throw new Exception("Could not apply Paramdef to copied AtkParam_Npc!");
        }

        // Make sure SaveParam() writes the modified copy
        _parms[attackParamPath] = npcAttackParamsNew;
    }

    private void SaveParam()
    {
        foreach (BinderFile file in _parambnd.Files)
        {
            string name = Path.GetFileNameWithoutExtension(file.Name);
            if (_parms.ContainsKey(name))
                file.Bytes = _parms[name].Write();
        }

        //_parambnd.Write("./Fog Gate Randomizer/Fog Gate Randomizer/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx");
        _parambnd.Write(
            Path.Join(SettingsManager.GetModLocationPath(), 
                "Fog Gate Randomizer/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx"));
    }
    private void WriteBossHp(ParamBoss boss, int newHp)
    {
        npcParams[boss.NpcId]["hp"].Value = (uint)newHp;
    }
}