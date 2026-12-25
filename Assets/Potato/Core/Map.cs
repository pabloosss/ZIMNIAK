namespace Potato
{
    // Edges of the fenced farm. Saves, physics and the scene share them.
    public static class Map
    {
        public const float West=-13.6f, East=20.2f, South=-71, North=8, MidZ=(South+North)*.5f;
        // The road to the town runs behind the southern fence.
        public const float Road=South-6;
        public static bool Inside(float x,float z,float margin) =>
            x>=West-margin && x<=East+margin && z>=South-margin && z<=North+margin;
    }
}
