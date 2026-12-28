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

    public GameScaler2(FogGate startGate = null) //TODO: Remove
    {
        _maxTreeDepth = TreeUtil.GetDepth(startGate);
        _originalParams = new Dictionary<string, PARAM>();
        _scaledParams = new Dictionary<string, PARAM>();
        _startGate = startGate;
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
            
            //Console.WriteLine("Scaling " + linked.Name);

            if (linked.AreaEnemyList != null)
            {
                float areaScalingTier = linked.AreaEnemyList.ScalingTier;
                //Looping over every NpcParam Row belonging to this Fog Gate
                foreach (var npcId in linked.AreaEnemyList.EnemyNpcIds)
                {
                    if (processedNpcIds.Contains(npcId)) continue;
                
                    processedNpcIds.Add(npcId);
                
                    //Scaling HP
                    _scaledParams[NPC_PARAM_PATH][npcId]["hp"].Value =
                        GetScaledHp(_originalParams[NPC_PARAM_PATH][npcId], depth, areaScalingTier);
                    
                    //Console.WriteLine("Scaling HP: " +  _originalParams[NPC_PARAM_PATH][npcId].Name);

                    //Getting all Rows belonging to this NpcParamRow
                    List<PARAM.Row>? behaviorRows =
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
                                    .Value;*/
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
                    }
                }
            }

            
            foreach (var neighbour in linked.WalkNeighbours)
            {
                queue.Enqueue((neighbour, depth + 1));
            }

        }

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
        
        Console.WriteLine($"Scaling {row.Name} ({(uint)row["hp"].Value} --> {newHp}) ({multiplier})");

        return (uint)newHp;
    }

    private void ScaleAttack(int atkParamNpcId, float depth, float areaScalingTier)
    {
        if(_processedAttacks.Contains(atkParamNpcId)) return;
        _processedAttacks.Add(atkParamNpcId);
        
        depth = Math.Max(0.5f, depth);
        
        float progressionPercentage = depth / _maxTreeDepth;
        float progressionTier = progressionPercentage * 19;
        float multiplier = MathUtil.Remap(progressionTier / areaScalingTier, 0f, 1f, 0.15f, 1);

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
        
        /*Console.WriteLine(
            $"Scaled Attack {_originalParams[ATK_PARAM_NPC_PATH][atkParamNpcId].Name}: " +
            $"{atkPhys}, {atkMag}, {atkFire}, {atkThun} --> " +
            $"{atkPhysScaled}, {atkMagScaled}, " +
            $"{atkFireScaled}, {atkThunScaled} ({multiplier})");*/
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