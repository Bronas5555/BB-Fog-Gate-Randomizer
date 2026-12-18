namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling;

public class ParamNpc
{
    public int CharacterInitParamId;
    public string Name;
    public float ScalingTier;


    public ParamNpc(int characterInitParamId, string name, float scalingTier)
    {
        CharacterInitParamId = characterInitParamId;
        Name = name;
        ScalingTier = scalingTier;
    }
}