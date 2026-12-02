using UnityEngine;
using UnityEngine.UI;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Rellena el texto de créditos con autor, herramientas y licencias de recursos.
    /// </summary>
    public class CreditsController : MonoBehaviour
    {
        [SerializeField] private Text creditsBodyText;
        [SerializeField] private string authorName = "Estudiante / Autor del Proyecto";

        private void OnEnable()
        {
            if (creditsBodyText == null) return;

            creditsBodyText.text =
                "CÓDICE DE RUNAS: EL DESPERTAR ARCANO\n\n" +
                $"Diseño y Programación:\n{authorName}\n\n" +
                "Motor y Herramientas:\n" +
                "- Unity Engine (2D / WebGL Build)\n" +
                "- Lenguaje C# (.NET)\n" +
                "- Git & GitHub para control de versiones\n\n" +
                "Recursos Visuales y Sonoros (Licencia Propia / CC0):\n" +
                "- Sprites 2D y efectos WAV sintetizados originalmente para este proyecto (Dominio Público / CC0).\n" +
                "- Fondos y emblema rúnico generados para el proyecto (uso educativo sin fines de lucro).\n\n" +
                "Gracias por jugar.";
        }
    }
}
