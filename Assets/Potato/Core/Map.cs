namespace Potato
{
    // Edges of the land. Saves, physics and the scene share them.
    public static class Map
    {
        // Everywhere the player can walk: the fields south of the hall, the orchard to its west, the pond and
        // the forest to its east and the yard behind it.
        public const float West=-63, East=70, South=-114, North=46, MidX=(West+East)*.5f, MidZ=(South+North)*.5f;
        // The part where people and machines work: the fields and the yard in front of the hall.
        public const float FarmWest=-61.4f, FarmEast=68.4f, FarmNorth=8;
        // The road to the town runs behind the southern fence.
        public const float Road=South-6;
        // The orchard, from its north-western corner.
        public const float OrchardEast=-17, OrchardSouth=-4;
        // The pond, in metres.
        public const float PondX=34, PondZ=9, PondBank=8.4f;
        // The trees of the forest stand around a clearing.
        public const float ForestWest=46, ForestSouth=-4, ClearingX=58, ClearingZ=22, Clearing=6;
        public static bool Inside(float x,float z,float margin) =>
            x>=West-margin && x<=East+margin && z>=South-margin && z<=North+margin;
        public static bool OnFarm(float x,float z,float margin) =>
            x>=FarmWest-margin && x<=FarmEast+margin && z>=South-margin && z<=FarmNorth+margin;
        // Open ground outside the farm, where something worth the walk may turn up.
        public static readonly (float x,float z)[] Places=
        {
            (-23,4), (-36,12), (-52,30), (24,16), (42,-3), (ClearingX,ClearingZ), (52,34), (-4,39), (8.6f,38), (-26,36)
        };
    }
}
