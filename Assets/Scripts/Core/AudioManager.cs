using System.Collections.Generic;
using UnityEngine;

namespace FrozenEscape.Core
{
    /// <summary>
    /// Centralized audio manager handling background music and pooled 3D/2D sound effects.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private int sfxPoolSize = 12;

        private readonly List<AudioSource> _sfxPool = new List<AudioSource>();
        private int _sfxIndex;
        private float _masterVolume = 0.85f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            EnsureAudioSources();
            PlayAmbience(ProceduralAudioBank.WindAmbience, 0.18f);
        }

        private void EnsureAudioSources()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.playOnAwake = false;
                bgmSource.volume = 0.45f;
            }

            if (ambienceSource == null)
            {
                ambienceSource = gameObject.AddComponent<AudioSource>();
                ambienceSource.loop = true;
                ambienceSource.playOnAwake = false;
                ambienceSource.volume = 0.25f;
            }

            if (_sfxPool.Count == 0)
            {
                for (int i = 0; i < sfxPoolSize; i++)
                {
                    AudioSource src = gameObject.AddComponent<AudioSource>();
                    src.playOnAwake = false;
                    src.spatialBlend = 0f;
                    _sfxPool.Add(src);
                }
            }
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = _masterVolume;
        }

        public float GetMasterVolume() => _masterVolume;

        public void PlayBGM(AudioClip clip, float volume = 0.45f)
        {
            if (clip == null) return;
            EnsureAudioSources();
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;

            bgmSource.clip = clip;
            bgmSource.volume = volume;
            bgmSource.Play();
        }

        public void StopBGM()
        {
            if (bgmSource != null) bgmSource.Stop();
        }

        public void PlayAmbience(AudioClip clip, float volume = 0.25f)
        {
            if (clip == null) return;
            EnsureAudioSources();
            if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;

            ambienceSource.clip = clip;
            ambienceSource.volume = volume;
            ambienceSource.Play();
        }

        public void PlaySFX(AudioClip clip, float volume = 0.85f, float pitchJitter = 0.06f)
        {
            if (clip == null) return;
            EnsureAudioSources();

            AudioSource src = _sfxPool[_sfxIndex];
            _sfxIndex = (_sfxIndex + 1) % _sfxPool.Count;

            src.spatialBlend = 0f;
            src.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            src.volume = volume;
            src.PlayOneShot(clip);
        }

        public void PlaySFXAtPosition(AudioClip clip, Vector3 position, float volume = 0.9f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, volume * _masterVolume);
        }
    }
}
