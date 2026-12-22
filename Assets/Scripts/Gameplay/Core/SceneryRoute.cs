using System;

namespace TinyRoadTrip.Gameplay.Core
{
    // Which roadside biome a distance falls in, and how crowded the roadside is there.
    public static class SceneryRoute
    {
        // Biomes follow each other every biomeMeters and start over after the last one.
        public static int BiomeIndex(double meters, double biomeMeters, int biomeCount)
        {
            if (biomeCount <= 1 || biomeMeters <= 0 || meters <= 0) return 0;
            return (int)((long)Math.Floor(meters / biomeMeters) % biomeCount);
        }

        // Rises in a straight line from start at 0 m to 1 at fullMeters, then stays there.
        public static float Density(double meters, double fullMeters, float start)
        {
            if (fullMeters <= 0 || meters >= fullMeters) return 1f;
            if (meters <= 0) return start;
            return start + (1f - start) * (float)(meters / fullMeters);
        }
    }
}
