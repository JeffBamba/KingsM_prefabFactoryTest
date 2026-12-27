using Kings.Factory.Actors;
using static Kings.Factory.Actors.ActorProfile;

namespace Kings.Factory.FreeWalk
{
    // Only the Factory adapter knows which physical emitters and scale marks belong
    // to which location. A different prefab can supply its own calibration.
    public static class WalkLighting
    {
        // Visual only. Keep the floor calibration used by locomotion unchanged.
        public static float PlayerScale03(bool indoors) => indoors ? 1.35f : 1f;

        // Mercante 03: B06 measures about 146–151 px walking at 1080p.
        // Marks are in the 2160p gate, before the rig's pitch correction and
        // silhouette changes. Keep a little depth without a jump at the door.
        public static readonly ActorProfile Street03=Facade(
            new[]{new Mark(1497,268),new Mark(1660,276),new Mark(1810,282),new Mark(2040,290)});
        public static readonly ActorProfile Hall03=Room(
            new[]{new Mark(1400,268),new Mark(1466,272),new Mark(1499,274),
                  new Mark(1618,280),new Mark(1810,290)});

        // Sala A: stessa prospettiva del test al banco. 135% applicato una sola volta nel rig.
        public static readonly ActorProfile SalaA03=Room(
            new[]{new Mark(1420,210),new Mark(1456,290f*.745f),new Mark(1892,290),new Mark(1950,300)});

        public static ActorProfile For(bool hall,bool mercante03) =>
            mercante03 ? (hall ? Hall03 : Street03) : (hall ? Hall : Street);

        // B05 was painted at dusk. Lamps 3–8 in the facade tracks, then the windows.
        public static readonly ActorProfile Street=Facade(
            new[]{new Mark(1497,321),new Mark(1660,383),new Mark(1810,419),new Mark(2040,481)});
        static ActorProfile Facade(Mark[] marks) => new ActorProfile(marks,
            new[]{new Lamp(1554,1218,530,.41f,SourceKind.Lantern),new Lamp(2085,1215,530,.41f,SourceKind.Lantern),
                  new Lamp(1820,1362,480,.46f,SourceKind.Door),new Lamp(1095,1466,380,.39f,SourceKind.Candle),
                  new Lamp(456,1580,310,.27f,SourceKind.Lantern),new Lamp(85,1125,470,.23f,SourceKind.Lantern),
                  new Lamp(922,841,815,.19f,SourceKind.Window),new Lamp(1814,790,810,.18f,SourceKind.Window),
                  new Lamp(2680,846,850,.24f,SourceKind.Window)},45,.91f,-.085f,1.08f,-.52f,.83f,.22f);

        // Counter (483 px), native seat trajectory and occupied aisle (waitress
        // including hair ~539 px, merchant including hat 565 px) anchor this floor.
        public static readonly ActorProfile Hall=Room(
            new[]{new Mark(1400,407),new Mark(1466,445),new Mark(1499,483),
                  new Mark(1618,565),new Mark(1810,676)});
        static ActorProfile Room(Mark[] marks) => new ActorProfile(marks,
            new[]{new Lamp(361,1221,1410,1.58f,SourceKind.Hearth),new Lamp(770,1228,490,.38f,SourceKind.Candle),
                  new Lamp(1722,484,1200,.65f,SourceKind.Chandelier),new Lamp(851,844,520,.3f,SourceKind.Candle),
                  new Lamp(1296,922,500,.32f,SourceKind.Candle),new Lamp(1462,1098,390,.26f,SourceKind.Candle),
                  new Lamp(2047,1098,520,.48f,SourceKind.Candle),new Lamp(2420,1108,480,.40f,SourceKind.Candle),
                  new Lamp(2524,812,590,.42f,SourceKind.Candle),new Lamp(3077,1111,530,.43f,SourceKind.Candle)},
            169,.80f,.05f,1.16f,-.28f,.61f,.18f);
    }
}
