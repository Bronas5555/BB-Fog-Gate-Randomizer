using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class CentralYharnamEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        100020, 105241, 106030, 109100, 110010, 112400, 112401, 112402,
        117400, 117070, 117070, 124400, 124401, 127500, 200110, 252100,
        260241, 260240, 260242, 262410, 263400, 263433, 263440, 263450,
        263430, 263470, 263410, 264401, 264400, 264410, 271010,
    }, 1);

    public static readonly AreaEnemyList CascoigneEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        271000, 272000
    }, 2, true);

    public static readonly AreaEnemyList ClericBeastEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        500241
    }, 2, true);

    public static readonly AreaEnemyList StartArea = new AreaEnemyList(new List<int>
    {
        100021
    }, 0.5f);

    public static readonly AreaEnemyList SecretClinic = new AreaEnemyList(new List<int>
    {
        250060, 250061, 250062, 250063, 250064, 250065, 250066
    }, 7);
}