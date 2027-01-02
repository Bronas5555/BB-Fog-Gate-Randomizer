using System;
using System.Collections.Generic;
using System.Linq;
using BB_Fog_Gate_Randomizer.Emevd;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;

namespace BB_Fog_Gate_Randomizer.Randomizer;

public class FogRandomizer2
{
    private int           _seed;
    private List<FogGate> _allGates;
    private FogGate       _startGate;
    private Random        _random;

    private List<FogGate> unusedGates;

    public FogRandomizer2(int seed, List<FogGate> gates, FogGate startGate)
    {
        _seed = seed;
        _allGates = gates;
        _startGate = startGate;
        _random = new Random(seed);
    }

    public int Randomize()
    {
        try
        {
            Generate();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        return unusedGates.Count;
    }

    private void Generate()
    {
        PlayerState playerState = new PlayerState();
        
        //Gates which aren't used yet
        unusedGates = new List<FogGate>(_allGates);
        List<FogGate> queue = new List<FogGate>();
        //Gates which have been discovered (meaning a neighbouring gate is a randomized warp destination)
        //but which haven't themselves been linked to a random fog gate
        List<FogGate> discovered = new List<FogGate>();

        HashSet<FogGate> queued = new HashSet<FogGate>();
        
        queue.Add(_startGate);
        queued.Add(_startGate);
        unusedGates.Remove(_startGate);
        

        while (queue.Count > 0)
        {
            FogGate current = queue[0];
            queue.RemoveAt(0);
            FogGate? randomDestination = GetRandomUndiscoveredGate(unusedGates, discovered, current);

            if (randomDestination == null)
            {
                if (discovered.Count != 0)
                {
                    List<FogGate> discoveredWithoutSelf = discovered.Where(gate => gate != current).ToList();
                    if (discoveredWithoutSelf.Count == 0) discoveredWithoutSelf = discovered;
                    randomDestination = discoveredWithoutSelf[_random.Next(discoveredWithoutSelf.Count)];
                    Console.WriteLine("Used already discovered gate instead: " + randomDestination.Name + " with " + unusedGates.Count + " unused Gates");
                }
                else
                {
                    throw new InvalidOperationException("No more Gates");
                }
            }
            
            queue.Remove(randomDestination);
            
            Console.WriteLine($"Current gate: {current.Name} Linked Gate: {randomDestination.Name} ({randomDestination.WalkNeighbours.Count})");
            
            current.Link(randomDestination);
            
            randomDestination.PathRequirements.AddRange(current.PathRequirements);

            discovered.Remove(current);
            discovered.Remove(randomDestination);

            unusedGates.Remove(current);
            unusedGates.Remove(randomDestination);
            
            playerState.Collect(randomDestination.Rewards);
            
            //Walk Neighbour processing
            foreach (var neighbour in randomDestination.WalkNeighbours)
            {
                neighbour.PathRequirements.AddRange(randomDestination.PathRequirements);
                if (!neighbour.IsAccessible(playerState))
                {
                    neighbour.PathRequirements.AddRange(neighbour.Requirements);
                }
                
                playerState.Collect(neighbour.Rewards);
                
                //unusedGates.Remove(neighbour);
                
                if(queued.Add(neighbour))
                {
                    queue.Add(neighbour);
                    discovered.Add(neighbour);
                }
                
                Console.WriteLine("Added neighbour " +  neighbour.Name);
            }
        }
    }

    private FogGate? GetRandomUndiscoveredGate(List<FogGate> candidates, List<FogGate> discoveredGates, FogGate current)
    {
        candidates.Remove(current);
        if(current.PathRequirements.Count != 0)
        {
            Console.WriteLine("Choosing gates without requirements: " + current.PathRequirements[0]);
            candidates = candidates
                .Where(gate => !gate.Rewards
                    .Any(req => current.PathRequirements.Contains(req))).ToList();
        }
        
        List<FogGate> undiscoveredCandidates = candidates.Where(gate => !discoveredGates.Contains(gate)).ToList();
        
        FogGate? candidate = GetRandomGate(undiscoveredCandidates);
        if(candidate != null) return candidate;
        Console.WriteLine("Couldn't choose undiscovered gate");
        candidate = GetRandomGate(candidates);
        if(candidate != null) return candidate;
        
        if(candidates.Count == 0)
        {
            Console.WriteLine("No gates found. Falling back to connecting already discovered gates");
            return null;
        }
        
        candidate = candidates[_random.Next(candidates.Count)];
        return candidate;
    }
    
    private FogGate? GetRandomGate(List<FogGate> candidates)
    {
        int rnd = _random.Next(3);
        //Randomly choose either corridor or crossing
        if (rnd == 0 || rnd == 1)
        {
            FogGate? corridorCandidate = GetRandomCorridor(candidates);
            
            if(corridorCandidate != null)
            {
                Console.WriteLine("Choose corridor\n");
                return corridorCandidate;
            }
            Console.WriteLine("Tried to get corridor but failed");
        }
        
        FogGate? crossingCandidate = GetRandomCrossing(candidates);
        if (crossingCandidate != null)
        {
            Console.WriteLine("Choose crossing\n");
            return crossingCandidate;
        }
        Console.WriteLine("Tried to get crossing but failed");
        

        //Fallback to crossing if no more corridors available
        if (rnd == 2)
        {
            FogGate? corridorCandidate = GetRandomCorridor(candidates);
            if(corridorCandidate != null)
            {
                Console.WriteLine("Choose corridor as fallback\n");
                return corridorCandidate;
            }
            Console.WriteLine("Tried to fallback to corridor but failed");
        }
        //If all of the above fails, choose a dead end
        FogGate? fallBackDeadEndCandidate = GetRandomDeadEnd(candidates);
        if (fallBackDeadEndCandidate != null)
        {
            Console.WriteLine("Choose deadend\n with " + candidates.Count + " candidates");
            return fallBackDeadEndCandidate;
        }
        Console.WriteLine("Tried to fall back to dead end gate but failed");
        Console.WriteLine("Couldn't choose fog gate with " + candidates.Count + " candidates\n");
        return null;
    }

    private FogGate? GetRandomDeadEnd(List<FogGate> candidates)
    {
        List<FogGate> deadEndCandidates = candidates.Where(gate => gate.WalkNeighbours.Count == 0).ToList();
        if(deadEndCandidates.Count == 0) return null;
        return deadEndCandidates[_random.Next(deadEndCandidates.Count)];
    }

    private FogGate? GetRandomCorridor(List<FogGate> candidates)
    {
        List<FogGate> corridorCandidates = candidates.Where(gate => gate.WalkNeighbours.Count == 1).ToList();
        if(corridorCandidates.Count == 0) return null;
        return corridorCandidates[_random.Next(corridorCandidates.Count)];
    }

    private FogGate? GetRandomCrossing(List<FogGate> candidates)
    {
        List<FogGate> crossingCandidates = candidates.Where(gate => gate.WalkNeighbours.Count >= 2).ToList();
        if(crossingCandidates.Count == 0) return null;
        return crossingCandidates[_random.Next(crossingCandidates.Count)];
    }
    
    
    public void WriteToEmevd()
    {
        EmevdHelper.WriteWarpsToEmevd(_startGate);
    }

    public FogGate GetStartGate()
    {
        return _startGate;
    }
    public int GetSeed()
    {
        return _seed;
    }

    public List<FogGate> GetGates()
    {
        return _allGates;
    }
}