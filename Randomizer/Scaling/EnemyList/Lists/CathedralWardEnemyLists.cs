using System.Collections.Generic;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling.EnemyList;

public class CathedralWardEnemyLists
{
    public static readonly AreaEnemyList MainAreaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        105240, 106021, 106101, 117300, 117301, 117460, 118011, 118010, 118012, 118014, 118013, 118015,
        124410, 124412, 124412, 124700, 200090, 202000, 260300, 260320, 262001, 262030, 262121, 263200,
        263681, 263550, 263581, 263530, 263202, 263270, 263252, 263250, 263203, 263254, 263233, 263273,
        263540, 263282, 263281, 263280, 263610, 263500, 263530, 263100, 263130, 264200, 264210, 264601,
        270120, 270100, 270142, 270102, 270112, 270100, 270122, 270152, 270161, 270121, 270142, 273101,
        273102, 273120, 273100, 504020, 514020, 750100, 273300
    }, 4, false);

    public static readonly AreaEnemyList VicarAmeliaEnemyNpcIds = new AreaEnemyList(new List<int>
    {
        502000
    }, 5, true);
}