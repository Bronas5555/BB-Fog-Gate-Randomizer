using System.Collections.Generic;
using BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyLists;

public class ResearchHallEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        6521, 6510, 6590, 6580, 6585, 6620, 6610, 6620, 6520, 6533,
        105350, 110351, 110350, 110352, 117350, 117351, 118800, 118801, 118802,
        262915, 262930, 262910, 262920, 270350, 402020, 402040, 402028, 402048,
        402050, 402060, 402021, 402026, 402024, 402044, 402025, 402045, 402010,
        402030, 402035, 402100, 402200, 402300, 412001, 412000, 402080, 402090,
        402281,
    }, 16);

    public static readonly AreaEnemyList LivingFailuresNpcIds = new AreaEnemyList(new List<int>
    {
        403000, 403010, 403020, 403030, 403050, 403100,
    }, 17, true);

    public static readonly AreaEnemyList LadyMariaNpcIds = new AreaEnemyList(new List<int>
    {
        452090, 452000,
        //Fishing Hamlet Main Area
        6511, 6520,
        105360, 118900, 256900, 256910, 404010, 404000, 404001, 404025, 404030, 404006,
        404005, 404020, 901050, 405000, 405020, 405100, 406000, 406010, 406015, 406005,
        407021, 407011, 407000, 408000,
    }, 18, true);
}