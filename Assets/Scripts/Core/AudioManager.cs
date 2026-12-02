using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Singleton persistente para música de fondo y efectos de sonido.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Fuentes de Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Música de Fondo")]
        public AudioClip bgmMenuExplore;
        public AudioClip bgmAction;
        public AudioClip bgmPuzzle;

        [Header("Efectos de Sonido")]
        public AudioClip sfxClick;
        public AudioClip sfxCollect;
        public AudioClip sfxInteract;
        public AudioClip sfxShoot;
        public AudioClip sfxHitGood;
        public AudioClip sfxHitBad;
        public AudioClip sfxRotate;
        public AudioClip sfxEnergyFlow;
        public AudioClip sfxVictory;
        public AudioClip sfxGameOver;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            ApplySavedVolumes();
        }

        public void ApplySavedVolumes()
        {
            musicSource.volume = SaveSystem.GetMusicVolume();
            sfxSource.volume = SaveSystem.GetSfxVolume();
        }

        public void SetMusicVolume(float volume)
        {
            SaveSystem.SetMusicVolume(volume);
            musicSource.volume = SaveSystem.GetMusicVolume();
        }

        public void SetSfxVolume(float volume)
        {
            SaveSystem.SetSfxVolume(volume);
            sfxSource.volume = SaveSystem.GetSfxVolume();
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, SaveSystem.GetSfxVolume());
        }

        public void PlayClick() => PlaySFX(sfxClick);
        public void PlayCollect() => PlaySFX(sfxCollect);
        public void PlayInteract() => PlaySFX(sfxInteract);
        public void PlayShoot() => PlaySFX(sfxShoot);
        public void PlayHitGood() => PlaySFX(sfxHitGood);
        public void PlayHitBad() => PlaySFX(sfxHitBad);
        public void PlayRotate() => PlaySFX(sfxRotate);
        public void PlayEnergyFlow() => PlaySFX(sfxEnergyFlow);
        public void PlayVictory() => PlaySFX(sfxVictory);
        public void PlayGameOver() => PlaySFX(sfxGameOver);
    }
}
