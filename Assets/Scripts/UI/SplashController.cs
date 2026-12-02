using System.Collections;
using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Controla la pantalla de inicio (Splash) con logotipo y nombre del juego.
    /// </summary>
    public class SplashController : MonoBehaviour
    {
        [SerializeField] private float splashDuration = 2.8f;

        private void Start()
        {
            StartCoroutine(ProceedAfterDelay());
        }

        private void Update()
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
            {
                SceneLoader.LoadScene(SceneLoader.MainMenuScene);
            }
        }

        private IEnumerator ProceedAfterDelay()
        {
            yield return new WaitForSeconds(splashDuration);
            SceneLoader.LoadScene(SceneLoader.MainMenuScene);
        }
    }
}
