using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class NightmareFrontierEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6390, 6395,
        105330, 111012,
        118111, 118110, 118139, 118113, 118115, 118116, 118118, 118120, 118122,
        118124, 118126, 118127, 118129, 118130, 118131, 118132, 118134, 118135,
        118136, 118112, 119009, 119002, 119004, 119005, 119007,
        218400, 218300, 218310, 218320, 240010, 254000, 254010, 255000, 255010,
        256000,
    }, 7);

    public static readonly AreaEnemyList AmygdalaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        512000
    }, 8, true);
}