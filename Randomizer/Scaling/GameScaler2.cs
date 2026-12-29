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

    private HashSet<int> _processedAttacks;

    private bool _scaleSouls;

    public GameScaler2(FogGate startGate, bool scaleSouls) 
    {
        _maxTreeDepth = TreeUtil.GetDepth(startGate);
        _originalParams = new Dictionary<string, PARAM>();
        _scaledParams = new Dictionary<string, PARAM>();
        _startGate = startGate;
        _scaleSouls = scaleSouls;
        _processedAttacks = new HashSet<int>();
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
                
                    //Scaling HP
                    /*_scaledParams[NPC_PARAM_PATH][npcId]["hp"].Value =
                        GetScaledHp(_originalParams[NPC_PARAM_PATH][npcId], depth, areaScalingTier);*/
                    _scaledParams[NPC_PARAM_PATH][npcId]["getSoul"].Value = GetScaledSouls(npcId, depth, areaScalingTier);
                    _scaledParams[NPC_PARAM_PATH][npcId]["spEffectID6"].Value = GetScalingSpEffect(npcId, depth);
                    
                    //Console.WriteLine("Scaling HP: " +  _originalParams[NPC_PARAM_PATH][npcId].Name);

                    //Getting all Rows belonging to this NpcParamRow
                    /*List<PARAM.Row>? behaviorRows =
                        GetAllBehaviorRowsForNpcParamRow(_originalParams[NPC_PARAM_PATH][npcId]);

                    if (behaviorRows == null) continue;

                    //Looping over this npcParam rows behaviours
                    foreach (PARAM.Row behaviorRow in behaviorRows)
                    {
                        //Console.WriteLine("Scaling Attack: " + behaviorRow.Name);
                        //Depending on type of Attack
                        switch ((byte)behaviorRow["refType"].Value)
                        {
                            //Attack
                            case 0:
                            {
                                int atkParamNpcId = (int)behaviorRow["refId"].Value;
                                ScaleAttack(atkParamNpcId, depth, areaScalingTier);
                                break;
                            }
                            //Bullet
                            case 1:
                            {
                                int bulletId = (int)behaviorRow["refId"].Value;
                                /*int atkParamNpcId = (int)_originalParams[BULLET_PARAM_PATH][bulletId]["atkId_Bullet"]
                                    .Value;
                                PARAM bulletParam = _originalParams[BULLET_PARAM_PATH];
                                PARAM.Row? bulletRow = bulletParam[bulletId];
                                if (bulletRow == null)
                                {
                                    Console.WriteLine("[WARNING] Behaviour " + behaviorRow.Name + " links to missing Bullet " + bulletId);
                                    break;
                                };
                                PARAM.Cell cell = bulletRow["atkId_Bullet"];
                                int atkParamNpcId = (int)cell.Value;
                                ScaleAttack(atkParamNpcId, depth, areaScalingTier);
                                break;
                            }
                            //SpEffect
                            case 2:
                            {
                                break;
                            }
                        }
                    }*/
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

    private uint GetScaledSouls(int npcId, float depth, float areaScalingTier)
    {
        depth = Math.Max(0.5f, depth);
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = progressionTier / areaScalingTier;

        uint originalSouls = (uint)_originalParams[NPC_PARAM_PATH][npcId]["getSoul"].Value;
        uint newSouls = (uint)Math.Round(originalSouls * multiplier);
        
        Console.WriteLine($"    Scaled Souls for {_originalParams[NPC_PARAM_PATH][npcId].Name} ({originalSouls} -> {newSouls}) ({multiplier})");

        return newSouls;
    }

    private uint GetScaledHp(PARAM.Row row, float depth, float areaScalingTier)
    {
        if ((uint)row["hp"].Value == 1u) return 1u;
        depth = Math.Max(0.5f, depth);
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = progressionTier / areaScalingTier;

        if (row["hp"].Value.ToString().All(x => x == '9')) multiplier = 1;
        
        int newHp = (int)Math.Round((uint)row["hp"].Value * multiplier);
        
        Console.WriteLine($"    Scaling HP: {row.Name} ({(uint)row["hp"].Value} --> {newHp}) ({multiplier})");

        return (uint)newHp;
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

        byte newVig = (byte)(vig * multiplier);
        byte newEnd = (byte)(end * multiplier);
        byte newStr = (byte)Math.Max(str * multiplier, strMaxRequirement);
        byte newDex = (byte)Math.Max(dex * multiplier, dexMaxRequirement);
        byte newMag = (byte)Math.Max(mag * multiplier, magMaxRequirement);
        byte newFai = (byte)Math.Max(fai * multiplier, faiMaxRequirement);
        
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseVit"].Value = newVig;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseEnd"].Value = newEnd;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseStr"].Value = newStr;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseDex"].Value = newDex;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseMag"].Value = newMag;
        _scaledParams[CHARA_INIT_PARAM_PATH][npcId]["baseFai"].Value = newFai;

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
                
                Console.WriteLine(" Scaled Weapon for " + _originalParams[CHARA_INIT_PARAM_PATH][npcId].Name + ": " + weaponId + " --> " + newWeaponId + " (" + multiplier + ")");

                _scaledParams[CHARA_INIT_PARAM_PATH][npcId][pair.Key].Value = newWeaponId;
            }
        }
    }

    private void ScaleAttack(int atkParamNpcId, float depth, float areaScalingTier)
    {
        if(_processedAttacks.Contains(atkParamNpcId)) return;
        _processedAttacks.Add(atkParamNpcId);
        
        depth = Math.Max(0.5f, depth);
        
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = MathUtil.Remap(progressionTier / areaScalingTier, 0f, 1f, 0f, 1);
        multiplier *= 0.3333f;

        if (_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId] == null)
        {
            Console.WriteLine("[WARNING] Behavior / Bullet linked to non existent attack " +  atkParamNpcId);
            return;
        }
        
        ushort atkPhys = (ushort)_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkPhys"].Value;
        ushort atkMag = (ushort)_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkMag"].Value;
        ushort atkFire = (ushort)_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkFire"].Value;
        ushort atkThun = (ushort)_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkThun"].Value;

        ushort atkPhysScaled = (ushort)(atkPhys * multiplier);
        ushort atkMagScaled = (ushort)(atkMag * multiplier);
        ushort atkFireScaled = (ushort)(atkFire * multiplier);
        ushort atkThunScaled = (ushort)(atkThun * multiplier);
        
        _scaledParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkPhys"].Value = atkPhysScaled;
        _scaledParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkMag"].Value = atkMagScaled;
        _scaledParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkFire"].Value = atkFireScaled;
        _scaledParams[ATK_PARAM_NPC_PATH][atkParamNpcId]["atkThun"].Value = atkThunScaled;
        
        Console.WriteLine(
            $"    Scaled Attack {_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId].Name}: " +
            $"{atkPhys}, {atkMag}, {atkFire}, {atkThun} --> " +
            $"{atkPhysScaled}, {atkMagScaled}, " +
            $"{atkFireScaled}, {atkThunScaled} ({multiplier})");
    }

    private List<PARAM.Row>? GetAllBehaviorRowsForNpcParamRow(PARAM.Row row)
    {
        if ((int)row["behaviorVariationId"].Value == 0) return null;
        //BehaviorParam Ids are built from behaviorVariationId.
        // 2[behaviorVariationId]xxx
        string behaviorParamIdTemplate = "2" + row["behaviorVariationId"].Value;
        List<PARAM.Row> matched = _originalParams[BEHAVIOR_PARAM_PATH].Rows.FindAll(x =>
        {
            string idString = x.ID.ToString();
            string match;
            if (idString.Length >= 4) match = idString.Substring(0, idString.Length - 3);
            else match = "-1";
            return match == behaviorParamIdTemplate;
        });
        return matched;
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
}