using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class ForbiddenWoodsEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6500, 6100, 6401, 6545, 6540,
        105270, 112070, 112071, 117070,
        118052, 124500, 124501, 125001,
        125002, 126001, 126000, 126002,
        127400, 200200, 202006, 217000,
        217003, 217002, 217001, 250070,
        250171, 260020, 260020, 260060,
        263000, 263066, 263010, 263080,
        263070, 263061, 263081, 263050,
        263030, 263060, 263095, 263040,
        504030
    }, 6);

    public static readonly AreaEnemyList ShadowsOfYharnamNpcIds = new AreaEnemyList(new List<int>
    {
        212700, 212710, 212720, 212750, 212751, 503300,
    }, 7, true);

    public static readonly AreaEnemyList CaveEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        219400, 273400,
    }, 7);
}