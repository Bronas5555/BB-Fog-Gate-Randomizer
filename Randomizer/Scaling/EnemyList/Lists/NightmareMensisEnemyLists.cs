using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class NightmareMensisEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6440, 105260, 111600, 111610, 117600, 130000, 218610, 218600, 219600,
        225000, 225040, 226000, 240610, 240600, 256699, 515000, 516000
    }, 14);

    public static readonly AreaEnemyList MicolashEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        //Boss
        6380, 204600, 225020, 225000, 225020, 226000,
        //After (No Fog gate, so same area)
        117600, 118100, 118101, 118103, 124600, 127600,
        212620, 212610, 212600, 256600, 306000,
    }, 15, true);

    public static readonly AreaEnemyList WetNurseEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        551000,
    }, 16, true);
}