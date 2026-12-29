using System;
using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class AreaEnemyList
{
    public List<int> EnemyNpcIds;

    public float ScalingTier
    {
        get
        {
            //Hack: Scaling Tiers are set as 0 based, when they should be 1 based
            return field + 1f;
        }
        set;
    }

    public bool IsBossFight;

    public AreaEnemyList(List<int> enemyNpcIds, float scalingTier, bool isBossFight = false)
    {
        EnemyNpcIds = enemyNpcIds;
        ScalingTier = scalingTier;
        IsBossFight = isBossFight;
    }

    public AreaEnemyList Join(AreaEnemyList a)
    {
        EnemyNpcIds.AddRange(a.EnemyNpcIds);
        return new AreaEnemyList(EnemyNpcIds, Math.Max(ScalingTier, a.ScalingTier), a.IsBossFight || IsBossFight);
    }
}