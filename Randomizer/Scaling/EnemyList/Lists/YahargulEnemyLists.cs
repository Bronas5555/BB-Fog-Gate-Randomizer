using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class YahargulEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6140, 6531, 6651, 6340, 6350, 6360,
        100100, 105800, 105280, 118030, 118090, 118091, 118092,
        124080, 124800, 127800, 202000, 210005, 261800, 261840,
        261810, 261820, 261830, 262800, 262820, 262810,
        263800, 263801, 263810, 263830, 263831, 263835, 263841, 263850, 263851, 263860, 263870, 263681, 263895,
        264800, 264800, 264810, 264811, 310000, 310001,
        514000, 514010, 514030
    }, 10);

    public static readonly AreaEnemyList OneRebornEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        105810, 507000, 507100, 507200,
    }, 11, true);

}