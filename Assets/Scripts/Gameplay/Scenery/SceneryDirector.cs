using System.Collections.Generic;
using TinyRoadTrip.Gameplay.Core;
using UnityEngine;

namespace TinyRoadTrip.Gameplay
{
    // Fills both sides of the road with ground and props that ride down the screen with it. The biome changes
    // with the run's distance and the roadside gets busier; new biomes arrive from above the top edge.
    // Purely visual: nothing here has a collider.
    // Depth: everything shares sorting order 0 with the road and cars and sorts by Z (road 0, patches -0.04,
    // player -0.1), so the ground sits behind the road and props just in front of it. Within each layer a lower
    // object is slightly nearer, so ground strips overlap the strip above with their wavy edge.
    public class SceneryDirector : MonoBehaviour
    {
        [Tooltip("In driving order; starts over after the last one.")]
        [SerializeField] private SceneryBiome[] biomes;
        [Tooltip("Run distance per biome, metres. 1000 = 30 s at normal speed.")]
        [SerializeField, Min(1f)] private float biomeMeters = 1000f;
        [Tooltip("How busy the roadside is at the start of a run. 1 = the biome's own spacing.")]
        [SerializeField, Range(0.1f, 1f)] private float startDensity = 0.4f;
        [Tooltip("Distance at which the roadside reaches full density, metres.")]
        [SerializeField, Min(0f)] private float fullDensityMeters = 3000f;

        [Header("Placement")]
        [Tooltip("Outer edge of the road's kerb, world units from the middle.")]
        [SerializeField] private float roadHalfWidth = 2.81f;
        [Tooltip("Road length one ground strip covers, world units. The sprite is a little taller; the rest overlaps.")]
        [SerializeField, Min(0.5f)] private float groundPitch = 4f;

        [Header("Sources")]
        [SerializeField] private BackgroundScroller road;
        [SerializeField] private RunStats runStats;
        [SerializeField] private Camera targetCamera;

        private const float GroundZ = 0.06f;
        private const float PropZ = -0.02f;
        private const float DepthPerUnit = 0.001f;
        private const float KerbOverlap = 0.06f; // ground tucked under the road so no gap shows
        private const float SpawnMargin = 1f;
        private const float GroundLead = 2f; // more than the tallest prop, so ground exists before anything stands on it

        private sealed class Piece
        {
            public SpriteRenderer Renderer;
            public float Top; // world Y of the upper edge
            public float LayerZ;
        }

        private readonly List<Piece> active = new List<Piece>();
        private readonly Stack<Piece> spare = new Stack<Piece>();
        private float groundTop;                          // where the next pair of ground strips starts
        private readonly float[] propTop = new float[2];  // where the next prop starts: 0 left, 1 right
        private int lastSpriteId;
        // Ground runs ahead of the props, so props look up which biome's ground they stand on:
        // below borderY it is the old biome, above it the newest one.
        private SceneryBiome groundBiome;
        private SceneryBiome previousBiome;
        private float borderY;

        private void Start()
        {
            if (road == null) road = FindFirstObjectByType<BackgroundScroller>();
            if (runStats == null) runStats = FindFirstObjectByType<RunStats>();
            if (targetCamera == null) targetCamera = Camera.main;
            if (road == null || targetCamera == null || biomes == null || biomes.Length == 0)
            {
                Debug.LogWarning("SceneryDirector: needs biomes, a road and a camera. Scenery is off.", this);
                enabled = false;
                return;
            }

            float bottom = targetCamera.transform.position.y - targetCamera.orthographicSize;
            groundTop = bottom;
            propTop[0] = bottom + Random.Range(0f, 1f);
            propTop[1] = bottom + Random.Range(0f, 1f);
            Fill();
        }

        private void Update()
        {
            float move = road.Velocity * Time.deltaTime;
            float bottom = targetCamera.transform.position.y - targetCamera.orthographicSize;

            for (int i = active.Count - 1; i >= 0; i--)
            {
                Piece piece = active[i];
                piece.Top += move;
                if (piece.Top < bottom)
                {
                    piece.Renderer.gameObject.SetActive(false);
                    spare.Push(piece);
                    active[i] = active[active.Count - 1];
                    active.RemoveAt(active.Count - 1);
                    continue;
                }
                Vector3 position = piece.Renderer.transform.position;
                position.y += move;
                position.z = piece.LayerZ + position.y * DepthPerUnit;
                piece.Renderer.transform.position = position;
            }

            groundTop += move;
            borderY += move;
            propTop[0] += move;
            propTop[1] += move;
            Fill();
        }

        // Adds ground and props until both reach past the top edge of the view.
        private void Fill()
        {
            float top = targetCamera.transform.position.y + targetCamera.orthographicSize + SpawnMargin;
            double meters = runStats != null ? runStats.Meters : 0;
            SceneryBiome biome = biomes[SceneryRoute.BiomeIndex(meters, biomeMeters, biomes.Length)];
            if (biome == null) return;

            while (groundTop < top + GroundLead)
            {
                if (biome != groundBiome)
                {
                    previousBiome = groundBiome != null ? groundBiome : biome;
                    groundBiome = biome;
                    borderY = groundTop;
                }
                AddGround(biome.groundLeft, -1);
                AddGround(biome.groundRight, 1);
                groundTop += groundPitch;
            }

            float density = SceneryRoute.Density(meters, fullDensityMeters, startDensity);
            for (int side = 0; side < 2; side++)
                while (propTop[side] < top)
                    propTop[side] += AddProp(side, density);
        }

        private void AddGround(Sprite sprite, int direction)
        {
            if (sprite == null) return;
            float inner = roadHalfWidth - KerbOverlap;
            // Wide screens (tablets, browser) can show more roadside than the sprite covers; stretch it to the edge.
            float needed = targetCamera.orthographicSize * targetCamera.aspect - inner;
            float stretch = Mathf.Max(1f, needed / sprite.bounds.size.x);
            Place(sprite, new Vector2(direction * inner, groundTop), new Vector2(stretch, 1f), direction < 0, GroundZ);
        }

        // Adds one prop and returns the road length it used up, including the gap after it.
        private float AddProp(int side, float density)
        {
            bool beforeBorder = propTop[side] < borderY;
            SceneryBiome biome = beforeBorder ? previousBiome : groundBiome;
            float gap = Mathf.Max(0.1f, Random.Range(biome.spacing.x, biome.spacing.y));
            SceneryProp prop = Pick(biome, side == 0 ? ScenerySide.Left : ScenerySide.Right);
            if (prop == null) return gap / density;

            lastSpriteId = prop.sprite.GetInstanceID();
            float scale = Random.Range(prop.scale.x, prop.scale.y);
            Vector2 size = prop.sprite.bounds.size * scale;
            float toBorder = borderY - propTop[side];
            if (beforeBorder && size.y > toBorder) return toBorder + 0.3f; // would hang over the next biome's ground
            float x = roadHalfWidth + Random.Range(prop.kerbGap.x, prop.kerbGap.y) + size.x * 0.5f;
            Place(prop.sprite, new Vector2(side == 0 ? -x : x, propTop[side] + size.y * 0.5f), new Vector2(scale, scale),
                prop.facesRoad && side == 1, PropZ);
            return size.y + (gap + size.y * (1f - density)) / density;
        }

        // Weighted pick that skips the previous sprite when there is another choice.
        private SceneryProp Pick(SceneryBiome biome, ScenerySide side)
        {
            SceneryProp fallback = null;
            SceneryProp chosen = null;
            float total = 0f;
            foreach (SceneryProp prop in biome.props)
            {
                if (prop.sprite == null || prop.weight <= 0f) continue;
                if (prop.side != ScenerySide.Both && prop.side != side) continue;
                if (prop.sprite.GetInstanceID() == lastSpriteId) { fallback = prop; continue; }
                total += prop.weight;
                if (Random.value * total <= prop.weight) chosen = prop;
            }
            return chosen ?? fallback;
        }

        private void Place(Sprite sprite, Vector2 position, Vector2 scale, bool flipX, float layerZ)
        {
            Piece piece = spare.Count > 0 ? spare.Pop() : CreatePiece();
            piece.LayerZ = layerZ;
            piece.Renderer.sprite = sprite;
            piece.Renderer.flipX = flipX;
            Transform t = piece.Renderer.transform;
            t.position = new Vector3(position.x, position.y, layerZ + position.y * DepthPerUnit);
            t.localScale = new Vector3(scale.x, scale.y, 1f);
            piece.Renderer.gameObject.SetActive(true);
            piece.Top = piece.Renderer.bounds.max.y;
            active.Add(piece);
        }

        private Piece CreatePiece()
        {
            var go = new GameObject("Scenery");
            go.transform.SetParent(transform, false);
            return new Piece { Renderer = go.AddComponent<SpriteRenderer>() };
        }
    }
}
