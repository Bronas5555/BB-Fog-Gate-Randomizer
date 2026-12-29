using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class HemwickEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        105220, 114000, 117000, 118040, 118041, 200000,
        261000, 261010, 261020, 261030, 261040,
        262310, 263180, 264100,
    }, 6);

    public static readonly AreaEnemyList BossEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        205010, 210020,
    }, 7, true);

    public static readonly AreaEnemyList PreAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        205220, 263182, 114000
    }, 5);
}