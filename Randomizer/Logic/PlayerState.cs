using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Fog;

public class PlayerState
{
    public HashSet<Item>   Items          { get; } = new();
    public HashSet<string> DefeatedBosses { get; } = new();

    public HashSet<string> WorldStates { get; } = new();

    public PlayerState()
    { }

    public PlayerState(PlayerState other)
    {
        Items = new HashSet<Item>(other.Items);
        DefeatedBosses = new HashSet<string>(other.DefeatedBosses);
    }

    public void Collect(List<Requirement> requirements)
    {
        foreach (var item in requirements)
        {
            switch (item.Type)
            {
                case RequirementType.Item : Items.Add(item.Item); break;
                case RequirementType.BossDefeated : DefeatedBosses.Add(item.Value); break;
                case RequirementType.WorldState : WorldStates.Add(item.Value); break;
            }
            Collect(item.AdditionalRequirements);
            
        }
    }

    public void UnCollect(List<Requirement> requirements)
    {
        foreach (var item in requirements)
        {
            switch (item.Type)
            {
                case RequirementType.Item : Items.Remove(item.Item); break;
                case RequirementType.BossDefeated : DefeatedBosses.Remove(item.Value); break;
                case RequirementType.WorldState : WorldStates.Remove(item.Value); break;
            }
            UnCollect(item.AdditionalRequirements);
            
        }
    }

    public PlayerState Clone()
    {
        return new PlayerState(this);
    }
}