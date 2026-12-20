using System.Collections.Generic;
using System.Linq;

namespace BB_Fog_Gate_Randomizer.Randomizer.Fog;

public class Requirement
{
    public RequirementType Type { get; }

    public Item Item { get; }
    public string Value { get; }
    public RequirementLogicType? LogicType;

    public List<Requirement> AdditionalRequirements;
    
    public Requirement(Item item)
    {
        Type = RequirementType.Item;
        Item = item;
        LogicType = null;
        AdditionalRequirements = new();
    }
    public Requirement(Item item, List<Requirement> additionalRequirements, RequirementLogicType logicType)
    {
        Type = RequirementType.Item;
        Item = item;
        AdditionalRequirements = additionalRequirements;
        LogicType = logicType;
    }
    
    public Requirement(RequirementType type, string value)
    {
        Type = type;
        Value = value;
        AdditionalRequirements = new();
        LogicType = null;
    }
    
    public bool IsMet(PlayerState player)
    {
        if (LogicType == null)
        {
            switch(Type)
            {
                case RequirementType.Item:
                    return player.Items.Contains(Item);
            
                case RequirementType.BossDefeated:
                    return player.DefeatedBosses.Contains(Value);
            
                case RequirementType.WorldState:
                    return player.WorldStates.Contains(Value);
            }
            return false;
        }
        if (LogicType == RequirementLogicType.AND)
        {
            switch(Type)
            {
                case RequirementType.Item:
                    return player.Items.Contains(Item) && AdditionalRequirements.All(requirement => requirement.IsMet(player));
            
                case RequirementType.BossDefeated:
                    return player.DefeatedBosses.Contains(Value) && AdditionalRequirements.All(requirement => requirement.IsMet(player));
            
                case RequirementType.WorldState:
                    return player.WorldStates.Contains(Value) && AdditionalRequirements.All(requirement => requirement.IsMet(player));
            }
            return false;
        }
        if (LogicType == RequirementLogicType.OR)
        {
            switch(Type)
            {
                case RequirementType.Item:
                    return player.Items.Contains(Item) || AdditionalRequirements.Any(requirement => requirement.IsMet(player));
            
                case RequirementType.BossDefeated:
                    return player.DefeatedBosses.Contains(Value) || AdditionalRequirements.Any(requirement => requirement.IsMet(player));
            
                case RequirementType.WorldState:
                    return player.WorldStates.Contains(Value) || AdditionalRequirements.Any(requirement => requirement.IsMet(player));
            }
            return false;
        }
        throw new System.NotImplementedException("Not implemented Logic Type");
    }

    public override string ToString()
    {
        string result = "(";
        switch(Type)
        {
            case RequirementType.Item: result += Item.Name; break;
            case RequirementType.BossDefeated: result += Value; break;
            case RequirementType.WorldState: result += Value; break;
        }

        foreach (var additionalRequirement in AdditionalRequirements)
        {
            if (LogicType == RequirementLogicType.AND)
            {
                result += " and " + additionalRequirement.ToString();
            }
            else if (LogicType == RequirementLogicType.OR)
            {
                result += " or " + additionalRequirement.ToString();
            }
        }

        if (result != "") return result + ")";
        return "Error, Unknown RequirementType";
    }
}

public enum RequirementType
{
    Item,
    BossDefeated,
    WorldState
}

public enum RequirementLogicType
{
    AND,
    OR
}