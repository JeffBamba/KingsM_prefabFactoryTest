using Kings.Factory.Actors;
using static Kings.Factory.Actors.ActorProfile;

namespace Kings.Factory.FreeWalk
{
    // Only the Factory adapter knows which physical emitters and scale marks belong
    // to which location. A different prefab can supply its own calibration.
    public static class WalkLighting
    {
        // B05 was painted at dusk. Lamps 3–8 in the facade tracks, then the windows.
        public static readonly ActorProfile Street=new ActorProfile(
            new[]{new Mark(1497,321),new Mark(1660,383),new Mark(1810,419),new Mark(2040,481)},
            new[]{new Lamp(1554,1218,530,.41f,7),new Lamp(2085,1215,530,.41f,6),
                  new Lamp(1820,1362,480,.46f),new Lamp(1095,1466,380,.39f,8),
                  new Lamp(456,1580,310,.27f,7),new Lamp(85,1125,470,.23f,4),
                  new Lamp(922,841,815,.19f),new Lamp(1814,790,810,.18f),
                  new Lamp(2680,846,850,.24f)},45,.91f,-.085f,1.08f,-.52f,.83f,.22f);

        // Counter (483 px), native seat trajectory and occupied aisle (waitress
        // including hair ~539 px, merchant including hat 565 px) anchor this floor.
        public static readonly ActorProfile Hall=new ActorProfile(
            new[]{new Mark(1400,407),new Mark(1466,445),new Mark(1499,483),
                  new Mark(1618,565),new Mark(1810,676)},
            new[]{new Lamp(361,1221,1410,1.58f,5.6f),new Lamp(770,1228,490,.38f,8.2f),
                  new Lamp(1722,484,1200,.65f,3.8f),new Lamp(851,844,520,.3f,7.8f),
                  new Lamp(1296,922,500,.32f,7),new Lamp(1462,1098,390,.26f,8.4f),
                  new Lamp(2047,1098,520,.48f,6.6f),new Lamp(2420,1108,480,.40f,7.5f),
                  new Lamp(2524,812,590,.42f,5.9f),new Lamp(3077,1111,530,.43f,8)},
            169,.80f,.05f,1.16f,-.28f,.61f,.18f);
    }
}
