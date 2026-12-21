using System;
using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    public enum ScenerySide { Both = 0, Left = 1, Right = 2 }

    [Serializable]
    public class SceneryProp
    {
        public Sprite sprite;
        [Tooltip("Relative chance among the props allowed on the same side.")]
        [Min(0f)] public float weight = 1f;
        public ScenerySide side = ScenerySide.Both;
        [Tooltip("Random size multiplier, min to max.")]
        public Vector2 scale = Vector2.one;
        [Tooltip("Gap between the road's kerb and the prop's nearest edge, world units, min to max. " +
                 "Tall phones show about 0.9 units of roadside; the rest is cut off by the screen edge.")]
        public Vector2 kerbGap = new Vector2(0.05f, 0.4f);
        [Tooltip("The art points right. Tick to mirror it on the right side so it always points at the road (lamps).")]
        public bool facesRoad;
    }

    // One stretch of roadside: the ground on each side and the things standing on it.
    [CreateAssetMenu(menuName = "Tiny Road Trip/Scenery Biome", fileName = "Biome_")]
    public class SceneryBiome : ScriptableObject
    {
        [Tooltip("Drawn for the right side with the kerb on its left edge and the pivot at the bottom left; " +
                 "the left side is mirrored. The wavy top overlaps the next strip.")]
        public Sprite groundLeft;
        public Sprite groundRight;
        [Tooltip("Free road length between props at full density, world units, min to max. Lower density spreads them out.")]
        public Vector2 spacing = new Vector2(0.2f, 1.2f);
        public SceneryProp[] props = Array.Empty<SceneryProp>();
    }
}
