using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class AreaEnemyList
{
    public List<int> EnemyNpcIds;
    public float ScalingTier;

    public AreaEnemyList(List<int> enemyNpcIds, float scalingTier)
    {
        EnemyNpcIds = enemyNpcIds;
        ScalingTier = scalingTier;
    }
}