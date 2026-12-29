using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class OldYharnamEnemyLists
{
    public static readonly AreaEnemyList BloodStarvedBeastEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        209000
    }, 7, true);

    public static readonly AreaEnemyList PaarlEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        508000
    }, 12, true);

    public static readonly AreaEnemyList StaircaseEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        100060
    }, 5);

    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6153, 6310, 6650, 6300, 6530,
        100060, 105230, 109000, 109003, 109010, 109800, 117100, 118020, 118021, 118022, 129010, 710000
    }, 6);
}