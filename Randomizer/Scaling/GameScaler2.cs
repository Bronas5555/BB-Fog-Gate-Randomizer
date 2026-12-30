using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;
using BB_Fog_Gate_Randomizer.Randomizer.Util;
using BB_Fog_Gate_Randomizer.Settings;
using BB_Fog_Gate_Randomizer.Util;
using HarfBuzzSharp;
using SoulsFormats;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling;

public class GameScaler2
{
    private Dictionary<string, PARAM> _originalParams;
    private Dictionary<string, PARAM> _scaledParams;
    private BND4 _paramBnd;
    private float _maxTreeDepth;

    private FogGate _startGate;
    

    private bool _scaleSouls;
    
    private static Dictionary<int, List<int>> _bossGameAreaParam = new Dictionary<int, List<int>>()
    {
        { 510000, [3200800] },
        { 232000, [2500800] },
        { 502000, [2400800] },
        { 500241, [2410800] },
        { 271000, [2410810, 2410811] },
        { 272000, [2410810, 2410811] },
        { 455000, [3600801] },
        { 212700, [2700800] },
        { 205010, [2200800] },
        { 409000, [3400801] },
        { 450000, [3400850] },
        { 512000, [3300800] },
        { 6380,   [2600850] },
        { 551000, [2600803] },
        { 209000, [2300800] },
        { 508000, [2300810] },
        { 403000, [3500850] },
        { 452090, [3500800] },
        { 250080, [2420811] },
        { 251000, [2420800] },
        { 105810, [2800803] }
    };

    public GameScaler2(FogGate startGate, bool scaleSouls) 
    {
        _maxTreeDepth = TreeUtil.GetDepth(startGate);
        _originalParams = new Dictionary<string, PARAM>();
        _scaledParams = new Dictionary<string, PARAM>();
        _startGate = startGate;
        _scaleSouls = scaleSouls;
        SetupParams();
    }

    public void Scale()
    {
        HashSet<FogGate> processedGates = new HashSet<FogGate>();
        HashSet<int> processedNpcIds = new HashSet<int>();
        
        //BFS over tree
        Queue<(FogGate gate, int depth)> queue = new Queue<(FogGate gate, int depth)>();
        queue.Enqueue((_startGate, 0));

        while (queue.Count > 0)
        {
            (FogGate gate, int depth) = queue.Dequeue();
            FogGate current = gate;
            FogGate linked = current.LinkedFogGate;

            if (processedGates.Contains(current) || processedGates.Contains(linked)) continue;
            
            processedGates.Add(current);
            processedGates.Add(linked);
            
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Scaling " + linked.Name);

            if (linked.AreaEnemyList != null)
            {
                float areaScalingTier = linked.AreaEnemyList.ScalingTier;
                //Looping over every NpcParam Row belonging to this Fog Gate
                foreach (var npcId in linked.AreaEnemyList.EnemyNpcIds)
                {
                    if (processedNpcIds.Contains(npcId)) continue;
                
                    processedNpcIds.Add(npcId);

                    //If this NpcId is an npc
                    if (npcId.ToString().Length == 4)
                    {
                        ScaleNpc(npcId, depth, areaScalingTier);
                    }
                    
                    //_scaledParams[NPC_PARAM_PATH][npcId]["getSoul"].Value = GetScaledSouls(npcId, depth, areaScalingTier);
                    _scaledParams[NPC_PARAM_PATH][npcId]["spEffectID6"].Value = GetScalingSpEffect(npcId, depth);
                    
                    if(_scaleSouls) ScaleSouls(npcId, depth, areaScalingTier);
                }
            }
            
            foreach (var neighbour in linked.WalkNeighbours)
            {
                queue.Enqueue((neighbour, depth + 1));
            }
        }
    }

    private int GetScalingSpEffect(int npcId, float depth)
    {
        int originalSpEffectId = (int)_originalParams[NPC_PARAM_PATH][npcId]["spEffectID6"].Value;

        if (originalSpEffectId == 0 ||
            originalSpEffectId == -1 ||
            originalSpEffectId < 7000 || 
            (originalSpEffectId > 7030 && originalSpEffectId <= 7455) ||
            originalSpEffectId > 7488)
        {
            Console.WriteLine("[WARNING] " + _originalParams[NPC_PARAM_PATH][npcId].Name + " has unexpected SpEffect " + originalSpEffectId + " in Slot 6");
            return originalSpEffectId;
        }
        
        depth = Math.Max(0.5f, depth);
        float progressionPercentage = depth / _maxTreeDepth;
        
        int[] spEffectIds = new int[]
        {
            7001, 7002, 7003, 7004, 7007, 7006, 7008, 7009, 7010, 7011, 7013, 7014, 7015, 7016, 7017, 7019, 7020, 7021, 7022,
        };
        
        int index = (int)Math.Round(progressionPercentage * (spEffectIds.Length - 1));
        int scaledSpEffectId = spEffectIds[index];

        
        Console.WriteLine($"    Scaled Sp Effect ID: {originalSpEffectId} --> {scaledSpEffectId} ({progressionPercentage})");
        
        return scaledSpEffectId;
    }

    private void ScaleSouls(int npcId, float depth, float areaScalingTier)
    {
        depth = Math.Max(0.5f, depth);
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = progressionTier / areaScalingTier;
        
        //Boss Souls aren't defined through NpcParam, they are in GameAreaParam
        if (_bossGameAreaParam.ContainsKey(npcId))
        {
            foreach (var gameAreaParamId in _bossGameAreaParam[npcId])
            {
                uint originalSouls =
                    (uint)_originalParams[GAME_AREA_PARAM_PATH][gameAreaParamId]["bonusSoul_single"].Value;
                uint newSouls = (uint)Math.Round(originalSouls * multiplier);
                
                _scaledParams[GAME_AREA_PARAM_PATH][gameAreaParamId]["bonusSoul_single"].Value = newSouls;
                
                Console.WriteLine($"    Scaled Souls for {_originalParams[GAME_AREA_PARAM_PATH][gameAreaParamId].Name} ({originalSouls} -> {newSouls}) ({multiplier})");
            }
            
        }
        else
        {
            

            uint originalSouls = (uint)_originalParams[NPC_PARAM_PATH][npcId]["getSoul"].Value;
            uint newSouls = (uint)Math.Round(originalSouls * multiplier);
        
            Console.WriteLine($"    Scaled Souls for {_originalParams[NPC_PARAM_PATH][npcId].Name} ({originalSouls} -> {newSouls}) ({multiplier})");

            _scaledParams[NPC_PARAM_PATH][npcId]["getSoul"].Value = newSouls;
        }
    }

    private void ScaleNpc(int npcId, float depth, float areaScalingTier)
    {
        depth = Math.Max(0.5f, depth);
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = progressionTier / areaScalingTier;
        
        
        //------------------------
        //NPC Stat Scaling
        //------------------------
        int strMaxRequirement = 20;
        int dexMaxRequirement = 20;
        int magMaxRequirement = 16;
        int faiMaxRequirement = 20;

        byte vig = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseVit"].Value;
        byte end = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseEnd"].Value;
        byte str = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseStr"].Value;
        byte dex = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseDex"].Value;
        byte mag = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseMag"].Value;
        byte fai = (byte)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["baseFai"].Value;

        byte newVig = (byte)Math.Max(vig * multiplier, 1);
        byte newEnd = (byte)Math.Max(end * multiplier, 1);
        byte newStr = (byte)Math.Min(Math.Max(str * multiplier, strMaxRequirement), str);
        byte newDex = (byte)Math.Min(Math.Max(dex * multiplier, dexMaxRequirement), dex);
        byte newMag = (byte)Math.Min(Math.Max(mag * multiplier, magMaxRequirement), mag);
        byte newFai = (byte)Math.Min(Math.Max(fai * multiplier, faiMaxRequirement), fai);
        
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseVit"].Value = newVig;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseEnd"].Value = newEnd;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseStr"].Value = newStr;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseDex"].Value = newDex;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseMag"].Value = newMag;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseFai"].Value = newFai;
        
        Console.WriteLine($"    Scaled NPC {_originalParams[CHARA_INIT_PARAM_PATH][npcId].Name} | ({vig}, {end}, {str}, {dex}, {mag}, {fai}) --> ({newVig},  {newEnd}, {newStr}, {newDex}, {newMag}, {newFai}) ({multiplier})");

        //--------------------------------
        //NPC Weapon Level Scaling
        //--------------------------------

        Dictionary<string, int> weaponIds = new Dictionary<string, int>();
        int right1 = (int)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["equip_Wep_Right_GenId"].Value;
        int right2 = (int)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["equip_Subwep_Right_GenId"].Value;
        int left1  = (int)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["equip_Wep_Left_GenId"].Value;
        int left2  = (int)_originalParams[CHARA_INIT_PARAM_PATH][npcId]["equip_Subwep_Left_GenId"].Value;
        
        if(right1 != -1) weaponIds.Add("equip_Wep_Right_GenId", right1);
        if(right2 != -1) weaponIds.Add("equip_Subwep_Right_GenId", right2);
        if(left1 != -1) weaponIds.Add("equip_Wep_Left_GenId", left1);
        if(left2 != -1) weaponIds.Add("equip_Subwep_Left_GenId", left2);

        foreach (var pair in weaponIds)
        {
            string weaponId = pair.Value.ToString();
            //Bare Hands
            if (weaponId == "1000000") continue;
            if (weaponId.Length < 7)
            {
                Console.WriteLine("[WARNING] Character " + _originalParams[CHARA_INIT_PARAM_PATH][npcId].Name + "has unusal Weapon " + weaponId + ", which can't be scaled.");
                continue;
            }

            if (int.TryParse(weaponId.Substring(weaponId.Length - 4, 2), out int level))
            {
                int newLevel = (int)Math.Clamp(Math.Round(level * multiplier), 0, 10);

                string weaponIdBase = weaponId.Substring(0, weaponId.Length - 4);
                string newWeaponIdString = weaponIdBase + (newLevel * 100).ToString("0000");
                int newWeaponId = int.Parse(newWeaponIdString);
                
                Console.WriteLine("    Scaled Weapon for " + _originalParams[CHARA_INIT_PARAM_PATH][npcId].Name + ": " + weaponId + " --> " + newWeaponId + " (" + multiplier + ")");

                _scaledParams[CHARA_INIT_PARAM_PATH][npcId][pair.Key].Value = newWeaponId;
            }
        }
    }
    
    private void SetupParams()
    {
        List<PARAMDEF> paramdefs = new List<PARAMDEF>();

        foreach (var file in Directory.EnumerateFiles("./Assets/ParamDefs"))
        {
            PARAMDEF paramdef = PARAMDEF.XmlDeserialize(file);
            paramdefs.Add(paramdef);
        }
        
        //Applying Defs to PARAMS
        _paramBnd = BND4.Read("./Assets/Mod/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx");

        foreach (BinderFile file in _paramBnd.Files)
        {
            PARAM param = PARAM.Read(file.Bytes);

            if (param.ApplyParamdefCarefully(paramdefs))
            {
                _originalParams.Add(file.Name, param);
            }
        }

        //Making independent copies of the params.
        //Original Params are used for retrieving values,
        //Changes are written to the respective copy.
        foreach (KeyValuePair<string, PARAM> pair in _originalParams)
        {
            PARAM newParam = PARAM.Read(pair.Value.Write());
            
            newParam.ApplyParamdef(pair.Value.AppliedParamdef);
            
            _scaledParams.Add(pair.Key, newParam);
        }
    }

    public void SaveParams()
    {
        foreach (BinderFile file in _paramBnd.Files)
        {
            if (_scaledParams.ContainsKey(file.Name))
            {
                file.Bytes = _scaledParams[file.Name].Write();
            }
        }

        _paramBnd.Write(Path.Join(SettingsManager.GetModLocationPath(),
            "Fog Gate Randomizer/dvdroot_ps4/param/gameparam/gameparam.parambnd.dcx"));
    }
    
    private static readonly string BEHAVIOR_PARAM_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\BehaviorParam.param";

    private static readonly string BULLET_PARAM_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\Bullet.param";

    private static readonly string NPC_PARAM_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\NpcParam.param";

    private static readonly string ATK_PARAM_NPC_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\AtkParam_Npc.param";

    private static readonly string CHARA_INIT_PARAM_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\CharaInitParam.param";

    private static readonly string GAME_AREA_PARAM_PATH =
        "N:\\SPRJ\\data\\INTERROOT_ps4\\param\\GameParam\\64bit\\GameAreaParam.param";
}