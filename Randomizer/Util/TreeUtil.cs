using System;
using System.Collections.Generic;
using System.Linq;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;

namespace BB_Fog_Gate_Randomizer.Randomizer.Util;

public class TreeUtil
{
    public static int GetDepth(FogGate startGate)
    {
        Queue<FogGate> queue = new();
        queue.Enqueue(startGate);

        Dictionary<FogGate, int> depths = new Dictionary<FogGate, int>();
        depths[startGate] = 0;
        int maxDepth = 0;
        while (queue.Count > 0)
        {
            FogGate current = queue.Dequeue();
            FogGate linked = current.LinkedFogGate;
            if (depths.ContainsKey(linked)) continue;
            depths[linked] = depths[current] + 1;
            
            foreach (var neighbour in linked.WalkNeighbours)
            {
                depths[neighbour] = depths[linked];
                queue.Enqueue(neighbour);
            }
        }

        return depths.Values.MaxBy(x => x);
    }
    
}