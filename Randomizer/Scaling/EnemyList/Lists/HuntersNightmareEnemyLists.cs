using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class HuntersNightmareEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6570, 6510, 6630, 6602, 6501, 6504, 6542, 6502, 6505,
        105340, 117900, 118700, 118701, 129050, 209010, 210030, 901050,
        400010, 400020, 400002, 400000, 400022, 400028, 400026, 400025,
        401001, 401000, 401010, 407120, 409010, 124910,
        411060, 411041, 411000, 411060, 411041, 411000, 411051, 411030,
        413000, 414000, 414001,
    }, 12);

    public static readonly AreaEnemyList LudwigNpcIds = new AreaEnemyList(new List<int>
    {
        409000, 451000, 451001
    }, 14, true);

    public static readonly AreaEnemyList LaurenceNpcIds = new AreaEnemyList(new List<int>
    {
        450000
    }, 13, true);
}