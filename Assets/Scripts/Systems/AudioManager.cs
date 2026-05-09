using JourneyToTheWest.Data;
using UnityEngine;

namespace JourneyToTheWest.Systems
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [Header("背景音乐")]
        public AudioClip MainMenuMusic;
        public AudioClip TravelMusic;
        public AudioClip CampMusic;
        public AudioClip InteriorMusic;
        public AudioClip TensionMusic;

        [Header("环境/事件音效")]
        public AudioClip EventSting;

        [Range(0f, 1f)]
        [SerializeField] private float musicVolume = 0.65f;
        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 0.85f;

        private AudioSource musicSource;
        private AudioSource sfxSource;
        private string currentMusicKey = string.Empty;

        private void Awake()
        {
            musicSource = GetComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.volume = musicVolume;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.volume = sfxVolume;
        }

        public void RefreshForState(GameFlowState flowState, DayContext context, ResourceState resources)
        {
            if (flowState == GameFlowState.MainMenu)
            {
                PlayMusic("main-menu", MainMenuMusic);
                return;
            }

            if (resources != null && (resources.Fatigue >= 8 || resources.Health <= 3 || resources.Favor <= 20))
            {
                PlayMusic("tension", TensionMusic != null ? TensionMusic : TravelMusic);
                return;
            }

            if (context == null)
            {
                PlayMusic("travel", TravelMusic);
                return;
            }

            if (context.CurrentView == ViewMode.Camp || context.CurrentPhase == DayPhase.Dusk || context.CurrentPhase == DayPhase.Night)
            {
                PlayMusic("camp", CampMusic != null ? CampMusic : TravelMusic);
                return;
            }

            if (context.CurrentView == ViewMode.Interior)
            {
                PlayMusic("interior", InteriorMusic != null ? InteriorMusic : TravelMusic);
                return;
            }

            PlayMusic("travel", TravelMusic);
        }

        public void PlayEventCue(EventResolution resolution)
        {
            if (resolution == null)
            {
                return;
            }

            if (EventSting != null)
            {
                sfxSource.PlayOneShot(EventSting, sfxVolume);
            }
        }

        private void PlayMusic(string key, AudioClip clip)
        {
            if (currentMusicKey == key)
            {
                return;
            }

            currentMusicKey = key;
            if (clip == null)
            {
                musicSource.Stop();
                musicSource.clip = null;
                return;
            }

            musicSource.clip = clip;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
    }
}
