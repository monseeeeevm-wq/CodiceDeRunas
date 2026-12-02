using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Textura de brillo radial generada por código (sin importar archivos).
    /// </summary>
    public static class GlowSprite
    {
        private static Sprite cached;
        private static Material particleMat;

        public static Sprite Get()
        {
            if (cached != null) return cached;

            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(s / 2f, s / 2f)) / (s / 2f);
                    float a = Mathf.Clamp01(1f - d);
                    a *= a;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            tex.Apply();
            cached = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
            return cached;
        }

        public static Material ParticleMaterial()
        {
            if (particleMat != null) return particleMat;
            Shader sh = Shader.Find("Sprites/Default");
            particleMat = new Material(sh);
            particleMat.mainTexture = Get().texture;
            return particleMat;
        }
    }
}
