using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class UpperCathedralWardEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        100010, 105242, 106020, 117450, 118070, 252000, 252001, 270200, 270220, 270250
    }, 11);

    public static readonly AreaEnemyList CelestialEmissaryEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        250080, 250081, 250082, 250172, 257100, 257101,
    }, 12, true);

    public static readonly AreaEnemyList EbrietasEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        251000
    }, 14, true);
}