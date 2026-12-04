using UnityEngine;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Espinas mágicas: no dañan, pero ralentizan al jugador.
    /// </summary>
    public class ThornPatch : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D other)
        {
            PlayerTopDownController p = other.GetComponent<PlayerTopDownController>();
            if (p != null) p.ApplySlow(0.12f);
        }
    }
}
