using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class ByrgenwerthEnemyLists
{
    public static readonly AreaEnemyList ByrgenwerthEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6450, 6552, 6541, 6402,
        105320, 106200, 211000, 253200,
    }, 8, false);

    public static readonly AreaEnemyList RomEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        140010, 510000, 513000
    }, 9, true);

    public static readonly AreaEnemyList LectureBuildingNpcIds = new AreaEnemyList(new List<int>
    {
        111010, 273211, 274000, 274010, 274001, 274101, 274100, 274111,
    }, 13, false);
}