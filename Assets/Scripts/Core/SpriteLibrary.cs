using System.Collections.Generic;
using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Guarda todos los sprites del juego para poder pedirlos por nombre en tiempo de ejecución.
    /// </summary>
    public class SpriteLibrary : MonoBehaviour
    {
        public static SpriteLibrary Instance { get; private set; }

        [SerializeField] private Sprite[] sprites;
        private Dictionary<string, Sprite> map;

        private void Awake()
        {
            Instance = this;
            Build();
        }

        private void Build()
        {
            map = new Dictionary<string, Sprite>();
            if (sprites == null) return;
            foreach (Sprite s in sprites)
            {
                if (s != null) map[s.name] = s;
            }
        }

        public static Sprite Get(string name)
        {
            if (Instance == null) return null;
            if (Instance.map == null) Instance.Build();
            Sprite s;
            Instance.map.TryGetValue(name, out s);
            return s;
        }
    }
}
