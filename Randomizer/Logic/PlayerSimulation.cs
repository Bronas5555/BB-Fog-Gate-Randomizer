using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Fog;

public class PlayerSimulation
{
    public static bool IsValid(FogGate startGate)
    {
        return CheckGate(startGate, startGate);
    }

    private static bool CheckGate(FogGate currentGate, FogGate startGate)
    {
        foreach (var requirement in currentGate.Requirements)
        {
            if (!ExistsProviderOutsideSubtree([currentGate], startGate, requirement))
            {
                return false;
            }
        }

        foreach (var neighbour in currentGate.WalkNeighbours)
        {
            if (!IsValid(neighbour))
            {
                return false;
            }
        }

        return true;
    }

    private static bool ExistsProviderOutsideSubtree(List<FogGate> excludedGates, FogGate startGate, Requirement requirement)
    {
        PlayerState playerState = new PlayerState();
        
        Queue<FogGate> queue = new Queue<FogGate>();
        queue.Enqueue(startGate);
        playerState.Collect(startGate.Rewards);

        while (queue.Count > 0)
        {
            if (requirement.IsMet(playerState)) return true;
            
            FogGate current = queue.Dequeue();
            FogGate linked = current.LinkedFogGate;
            
            playerState.Collect(linked.Rewards);

            foreach (var neighbour in linked.WalkNeighbours)
            {
                if (neighbour.IsAccessible(playerState))
                {
                    queue.Enqueue(neighbour);
                }
                else
                {
                    foreach (var aRequirement in neighbour.Requirements)
                    {
                        excludedGates.Add(neighbour);
                        if (!ExistsProviderOutsideSubtree(excludedGates, startGate, aRequirement))
                        {
                            return false;
                        }
                    }
                    
                }
            }
        }

        return false;
    }
}