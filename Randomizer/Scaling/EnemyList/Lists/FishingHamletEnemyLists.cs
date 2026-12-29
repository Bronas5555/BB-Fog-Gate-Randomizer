using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class FishingHamletEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6511, 6520,
        105360, 118900, 256900, 256910, 404010, 404000, 404001, 404025, 404030, 404006,
        404005, 404020, 901050, 405000, 405020, 405100, 406000, 406010, 406015, 406005,
        407021, 407011, 407000, 408000,

    }, 18);

    public static readonly AreaEnemyList OrphanOfKosNpcIds = new AreaEnemyList(new List<int>
    {
        454000, 454100, 454300, 455000
    }, 19, true);

}