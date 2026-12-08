using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Motas de luz flotantes que dan ambiente a cada escena.
    /// </summary>
    public class AmbientFX : MonoBehaviour
    {
        public Color color = new Color(0.5f, 0.9f, 1f, 0.7f);
        public float rate = 10f;

        private void Start()
        {
            GameObject go = new GameObject("AmbientMotes");
            if (Camera.main != null) transform.SetParent(Camera.main.transform, false);
            transform.localPosition = new Vector3(0f, 0f, 10f);
            go.transform.SetParent(transform, false);
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.35f);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 120;

            var emission = ps.emission;
            emission.rateOverTime = rate;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(17f, 9f, 1f);

            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-0.15f, 0.15f);
            vel.y = new ParticleSystem.MinMaxCurve(0.1f, 0.35f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            var col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = g;

            var rend = go.GetComponent<ParticleSystemRenderer>();
            rend.material = GlowSprite.ParticleMaterial();
            rend.sortingOrder = 500;

            ps.Play();
        }
    }
}
