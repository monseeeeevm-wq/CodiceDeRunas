using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Utilidades para construir mundos 2D por código.
    /// </summary>
    public static class WorldKit
    {
        public static GameObject Prop(string sprite, Vector2 pos, float scale = 1f, float colRadius = 0f, Vector2? colOffset = null, bool flip = false)
        {
            GameObject go = new GameObject(sprite);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Get(sprite);
            sr.flipX = flip;
            YSort ys = go.AddComponent<YSort>();
            ys.isStatic = true;

            if (colRadius > 0f)
            {
                CircleCollider2D c = go.AddComponent<CircleCollider2D>();
                c.radius = colRadius;
                c.offset = colOffset ?? new Vector2(0f, 0.3f);
            }
            return go;
        }

        public static GameObject Ground(string sprite, Vector2 size)
        {
            GameObject go = new GameObject("Ground");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Get(sprite);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            sr.sortingOrder = -1000;
            return go;
        }

        public static void Walls(Vector2 half, float thickness = 3f)
        {
            GameObject root = new GameObject("Walls");
            AddWall(root.transform, new Vector2(0f, half.y + thickness / 2f), new Vector2(half.x * 2f + thickness * 2f, thickness));
            AddWall(root.transform, new Vector2(0f, -half.y - thickness / 2f), new Vector2(half.x * 2f + thickness * 2f, thickness));
            AddWall(root.transform, new Vector2(half.x + thickness / 2f, 0f), new Vector2(thickness, half.y * 2f));
            AddWall(root.transform, new Vector2(-half.x - thickness / 2f, 0f), new Vector2(thickness, half.y * 2f));
        }

        private static void AddWall(Transform parent, Vector2 pos, Vector2 size)
        {
            GameObject w = new GameObject("Wall");
            w.transform.SetParent(parent, false);
            w.transform.position = pos;
            BoxCollider2D b = w.AddComponent<BoxCollider2D>();
            b.size = size;
        }
    }
}
