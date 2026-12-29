using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class CainhurstEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        105250, 118082, 122000, 122002, 213510, 213500, 213530,
        215000, 215010, 219500, 233010, 233020, 233000, 233021,
        233011,
    }, 8, false);

    public static readonly AreaEnemyList MartyrLogariusEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        232000, 232100,
    }, 9, true);
}