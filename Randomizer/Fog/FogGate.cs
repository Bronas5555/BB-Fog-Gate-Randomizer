using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Emevd;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Fog;

public class FogGate
{
    public string            Name;
    public int               SpawnPointEntityId;
    public int               InteractionObjectEntityId;
    public MapName           MapName;
    public List<Requirement> Requirements;
    public List<Requirement> Rewards;
    public WarpEventType     WarpEventType;
    public int               RequiredEventFlag;
    public AreaEnemyList?    AreaEnemyList;

    //All Fog Gates which can be reached by walking from this Fog Gate
    //Can still be inaccessible due to Requirements
    public List<FogGate> WalkNeighbours = new();

    //Randomized Warp Destination
    public FogGate? LinkedFogGate;

    //Used during Randomization. Contains all requirements, which are needed to access this gate
    //Used to not put requirements after where they are needed
    public List<Requirement> PathRequirements = new();

    public FogGate(
        string name, 
        int spawnPointEntityId, 
        int interactionObjectEntityId, 
        MapName mapName,
        WarpEventType warpEventType = WarpEventType.FogGate,
        int requiredEventFlag = -1,
        AreaEnemyList? areaEnemyList = null
        )
    {
        Name = name;
        SpawnPointEntityId = spawnPointEntityId;
        InteractionObjectEntityId = interactionObjectEntityId;
        Requirements = new();
        Rewards = new();
        WarpEventType = warpEventType;
        MapName = mapName;
        RequiredEventFlag = requiredEventFlag;
        AreaEnemyList = areaEnemyList;
    }

    public FogGate(
        string name, 
        int spawnPointEntityId, 
        int interactionObjectEntityId, 
        List<Requirement> requirements, 
        List<Requirement> rewards,
        MapName mapName,
        WarpEventType warpEventType = WarpEventType.FogGate,
        int requiredEventFlag = -1,
        AreaEnemyList? areaEnemyList = null)
    {
        Name = name;
        SpawnPointEntityId = spawnPointEntityId;
        InteractionObjectEntityId = interactionObjectEntityId;
        Requirements = requirements;
        Rewards = rewards;
        WarpEventType = warpEventType;
        MapName = mapName;
        RequiredEventFlag = requiredEventFlag;
        AreaEnemyList = areaEnemyList;
    }
    
    public bool IsAccessible(PlayerState player)
    {
        foreach(var req in Requirements)
        {
            if(!req.IsMet(player))
                return false;
        }

        return true;
    }

    public void SetupWalkNeighbours(List<FogGate> walkNeighbours)
    {
        WalkNeighbours = walkNeighbours;
    }
    
    public void Link(FogGate other)
    {
        LinkedFogGate = other;
        other.LinkedFogGate = this;
    }
}