using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using BB_Fog_Gate_Randomizer.Util;

namespace BB_Fog_Gate_Randomizer.Randomizer.Scaling;

public class Bosses
{

        public static readonly ParamBoss Gascoigne1 =
                new ParamBoss(271000, [new NumberSpan(271000, 271060)], "Father Gascoigne Human", 1440, 1.089f);
        public static readonly ParamBoss Gascoigne2 =
                new ParamBoss(272000, [new NumberSpan(272000, 272024)], "Father Gascoigne Beast", 1440, 1.089f);

        public static readonly ParamBoss ClericBeast1 = new ParamBoss(500000,
                [new NumberSpan(3314, 3319), new NumberSpan(500100, 500800)], "Cleric Beast", 2700, 2.117f); //Parishioner
        public static readonly ParamBoss ClericBeast2 = new ParamBoss(500241,
                [new NumberSpan(3314, 3319), new NumberSpan(500100, 500800)], "Cleric Beast 2", 2700, 2.117f); //Parishioner

        public static readonly ParamBoss BloodStarvedBeast1 =
                new ParamBoss(209000, [new NumberSpan(209000, 209200)], "Blood Starved Beast 1", 2000, 2.362f); //Bloodthirsty Beast Ruins
        public static readonly ParamBoss BloodStarvedBeast2 =
                new ParamBoss(209010, [new NumberSpan(209000, 209200)], "Blood Starved Beast 2", 750, 2.362f); //Bloodthirsty Beast Ruins

        public static readonly ParamBoss WitchofHemwick1 =
                new ParamBoss(210020, [new NumberSpan(210000, 210066)], "Witch of Hemwick 1", 1200, 1); //Eye Collector
        public static readonly ParamBoss WitchofHemwick2 =
                new ParamBoss(210025, [new NumberSpan(210000, 210066)], "Witch of hemwick 2", 1200, 1); //Eye Collector for Old Castles
        public static readonly ParamBoss WitchOfHemwickAdd1 = 
                new ParamBoss(210000, [new NumberSpan(205000, 205026)], "Witch of Hemwick Add 1", 110, 1); //Eye Collector (Prison Granny) Sacrifice
        public static readonly ParamBoss WitchOfHemwickAdd2 = 
                new ParamBoss(210005, [new NumberSpan(205000, 205026)], "Witch of Hemwick Add 2", 110, 1); //Eye Collector (Jailer Granny) First Sacrifice
        public static readonly ParamBoss WitchOfHemwickAdd3 = 
                new ParamBoss(210030, [new NumberSpan(205000, 205026)], "Witch of Hemwick Add 3", 110, 1); //Eye Collector (Jailer Granny) Cathedral Ward D
        
        public static readonly ParamBoss VicarAmelia = new ParamBoss(502000,
                [new NumberSpan(3332, 3338), new NumberSpan(502000, 502140)], "Vicar Amelia", 2500, 3.083f); //Saint Beast Catherdal A

        public static readonly ParamBoss MartyLogarius =
                new ParamBoss(232000, [new NumberSpan(230000, 230095)], "Martyr Logarius", 1600, 5.139f); //King's Death Old Castle

        public static readonly ParamBoss ShadowOfYharnam1 = new ParamBoss(212700, [new NumberSpan(212000, 212555)],
                "Shadow of Yharnam (Sword)", 1425, 1.396f); //Dark Brigade

        public static readonly ParamBoss ShadowOfYharnam2 = new ParamBoss(212710, [new NumberSpan(212000, 212555)],
                "Shadow of Yharnam (Candle)", 900, 1.396f); 

        public static readonly ParamBoss ShadowOfYharnam3 = new ParamBoss(212720, [new NumberSpan(212000, 212555)],
                "Shadow of Yharnam (Hammer)", 800, 1.396f);

        public static readonly ParamBoss TheOneReborne1 =
                new ParamBoss(507000, [new NumberSpan(507000, 507670)], "The One Reborne 1", 1800, 7.152f); //The Failed evil god
        public static readonly ParamBoss TheOneReborne2 = 
                new ParamBoss(507100, [new NumberSpan(507000, 507670)], "The One Reborne 2 (People)", 1800, 7.152f);
        public static readonly ParamBoss TheOneReborne3 =
                new ParamBoss(507200, [new NumberSpan(507000, 507670)], "The One Reborne 3", 1800, 7.152f); //14, ''

        public static readonly ParamBoss DarkbeastPaarl =
                new ParamBoss(508000, [new NumberSpan(508000, 508730)], "Darkbeast Paarl", 1800, 2.789f); //torm Beast (Bone) First Sacrifice

        public static readonly ParamBoss RomVacuousSpider = new ParamBoss(510000,
                [new NumberSpan(3351, 3352), new NumberSpan(140000, 140090), new NumberSpan(510000, 510090)],
                "Rom, the Vacuous Spider", 1000, 2.798f); //Idiot Spider University

        public static readonly ParamBoss Amygdala1 =
                new ParamBoss(512000, [new NumberSpan(512000, 514320)], "Amygdala 1", 2200, 4.169f); //Evil God Fallen Angel ver hometown
        public static readonly ParamBoss Amygdala2 =
                new ParamBoss(512005, [new NumberSpan(512000, 514320)], "Amygdala 2", 2200, 4.169f);
        public static readonly ParamBoss Amygdala3 =
                new ParamBoss(512010, [new NumberSpan(512000, 514320)], "Amygdala 3", 2200, 4.169f);
        public static readonly ParamBoss Amygdala4 =
                new ParamBoss(512011, [new NumberSpan(512000, 514320)], "Amygdala 4", 2200, 4.169f);

        public static readonly ParamBoss WetNurse1 = new ParamBoss(550000,
                [new NumberSpan(3342, 3342), new NumberSpan(550000, 552141)], "Wet Nurse 1", 1800, 10.606f); //Lesser Demon
        public static readonly ParamBoss WetNurse2 = new ParamBoss(550009,
                [new NumberSpan(3342, 3342), new NumberSpan(550000, 552141)], "Wet Nurse 2", 1800, 10.606f);


        public static readonly ParamBoss CelestialEmissaryBoss1 =
                new ParamBoss(257000, [new NumberSpan(-1, -1)], "Celestial Emissionary 1", 850, 2.762f);
        public static readonly ParamBoss CelestialEmissaryBoss2 =
                new ParamBoss(257010, [new NumberSpan(-1, -1)], "Celestial Emissionary 2", 400, 2.762f);
        public static readonly ParamBoss CelestialEmissaryBossTentacles1 =
                new ParamBoss(257100, [new NumberSpan(-1, -1)], "Celestial Emissionary Tentacles 1", 450, 2.762f);
        public static readonly ParamBoss CelestialEmissaryBossTentacles2 =
                new ParamBoss(257101, [new NumberSpan(-1, -1)], "Celestial Emissionary Tentacles 2", 450, 2.762f);
        public static readonly ParamBoss CelestialEmissary =
                new ParamBoss(250080, [new NumberSpan(250000, 257100)], "Celestial Emissionary", 400, 2.762f);

        public static readonly ParamBoss CelestialEmissaryAdd1 =
                new ParamBoss(250000, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 1", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd2 =
                new ParamBoss(250060, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 2", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd3 =
                new ParamBoss(250061, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 3", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd4 =
                new ParamBoss(250062, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 4", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd5 =
                new ParamBoss(250063, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 5", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd6 =
                new ParamBoss(250064, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 6", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd7 =
                new ParamBoss(250065, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 7", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd8 =
                new ParamBoss(250066, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 8", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd9 =
                new ParamBoss(250064, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 9", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd10 =
                new ParamBoss(250070, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 10", 56, 2.762f); //Messenger from the Moon
        public static readonly ParamBoss CelestialEmissaryAdd11 =
                new ParamBoss(250081, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 11", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd12 =
                new ParamBoss(250082, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 12", 56, 2.762f);
        public static readonly ParamBoss CelestialEmissaryAdd13 =
                new ParamBoss(250090, [new NumberSpan(250000, 257100)], "Celestial Emissionary Add 13", 56, 2.762f);
        

        public static readonly ParamBoss Ebrietas = new ParamBoss(251000,
                [new NumberSpan(3343, 3343), new NumberSpan(251000, 251193)], "Ebrietas", 1800, 14.62f); //Child of the Moon Cathedral

        public static readonly ParamBoss Laurence =
                new ParamBoss(450000, [new NumberSpan(450100, 450996)], "Laurence", 2700, 15.819f); //Parishioner Omega

        public static readonly ParamBoss LivingFailures = new ParamBoss(403050,
                [new NumberSpan(6360, 6361), new NumberSpan(403100, 403420)], "Living Failures", 2700, 21.964f); //Patient B

        public static readonly ParamBoss LadyMaria1 =
                new ParamBoss(452000, [new NumberSpan(452000, 452725)], "Lady Maria 1", 1800, 8.808f); //Female Hunter
        public static readonly ParamBoss LadyMaria2 =
                new ParamBoss(452001, [new NumberSpan(452000, 452725)], "Lady Maria 2", 1800, 8.808f); //Female Hunter

        public static readonly ParamBoss Ludwig1 = new ParamBoss(451000,
                [new NumberSpan(3360, 3363), new NumberSpan(451100, 451610)], "Ludwig, the Accursed", 2400, 7.088f); //Ludwig
        public static readonly ParamBoss Ludwig2 = new ParamBoss(451001,
                [new NumberSpan(3360, 3363), new NumberSpan(451100, 451610)], "Ludwig, the Holy Blade", 2400, 7.088f); //Ludwig

        public static readonly ParamBoss OrphanOfKos =
                new ParamBoss(454000, [new NumberSpan(453000, 454500)], "Orphan of Kos", 2200, 14.965f); //Final Boss
        
        //Mandatory Enemies
        public static readonly ParamBoss OrphanageKeyBrainSucker1 = new ParamBoss(106020, [new NumberSpan(-1, -1)],
                "Brain Sucker 1 (Drops Orphanage Key)", 105, 1.361f);
        public static readonly ParamBoss OrphanageKeyBrainSucker2 = new ParamBoss(106021, [new NumberSpan(-1, -1)],
                "Brain Sucker 2 (Drops Orphanage Key)", 130, 1.361f);


}