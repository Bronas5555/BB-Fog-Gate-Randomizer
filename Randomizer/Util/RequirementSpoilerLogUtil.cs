using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Fog;

namespace BB_Fog_Gate_Randomizer.Randomizer.Util;

public class RequirementSpoilerLogUtil
{
    public static string RequirementListToString(List<Requirement>? requirements)
    {
        if (requirements == null) return "";
        string result = "";
        for (int i = 0; i < requirements.Count; i++)
        {
            if (i < requirements.Count - 1) result += requirements[i] + ", ";
            else result += requirements[i];
        }

        return result;
    }
}