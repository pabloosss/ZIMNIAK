namespace Potato
{
    // Edges of the land. Saves, physics and the scene share them.
    public static class Map
    {
        // Everywhere the player can walk: the farm with the orchard to the west, the pond and the forest
        // to the east and the yard behind the hall to the north.
        public const float West=-28, East=42, South=-71, North=46, MidX=(West+East)*.5f, MidZ=(South+North)*.5f;
        // The farm itself, inside the old fence. Only here do people, machines and fields need room.
        public const float FarmWest=-13.6f, FarmEast=20.2f, FarmNorth=8;
        // The road to the town runs behind the southern fence.
        public const float Road=South-6;
        // The pond, in metres.
        public const float PondX=32, PondZ=-15, PondBank=8.4f;
        // The trees of the forest stand around a clearing.
        public const float ForestWest=22.5f, ForestNorth=-30, ClearingX=32.5f, ClearingZ=-52, Clearing=6;
        public static bool Inside(float x,float z,float margin) =>
            x>=West-margin && x<=East+margin && z>=South-margin && z<=North+margin;
        public static bool OnFarm(float x,float z,float margin) =>
            x>=FarmWest-margin && x<=FarmEast+margin && z>=South-margin && z<=FarmNorth+margin;
        // Open ground outside the farm, where something worth the walk may turn up.
        public static readonly (float x,float z)[] Places=
        {
            (-23.8f,-9), (-23.8f,-28), (-23.8f,-50), (31,-3.5f), (25.2f,-24.5f), (ClearingX,ClearingZ), (30,-38), (-4,39), (8.6f,38), (-18,25)
        };
    }
}
