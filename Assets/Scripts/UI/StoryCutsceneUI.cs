using System;
using System.Collections;
using FrozenEscape.Core;
using FrozenEscape.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrozenEscape.UI
{
    /// <summary>
    /// Displays full-screen cinematic story slides between levels with smooth fade-in/fade-out,
    /// slide artwork, speaker name, unscaled typewriter narrative text, and Continue / Skip controls.
    /// </summary>
    public class StoryCutsceneUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image slideImage;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text speakerText;
        [SerializeField] private TMP_Text narrativeText;
        [SerializeField] private TMP_Text slideCounterText;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button skipButton;
        [SerializeField] private float charactersPerSecond = 55f;
        [SerializeField] private float fadeDuration = 0.35f;

        private StorySequenceSO _activeSequence;
        private Action _onComplete;
        private int _slideIndex;
        private bool _isTyping;
        private bool _isTransitioning;
        private Coroutine _typingCoroutine;

        private void OnEnable()
        {
            GameEvents.OnStoryRequested += StartStory;
        }

        private void OnDisable()
        {
            GameEvents.OnStoryRequested -= StartStory;
        }

        private void Awake()
        {
            if (panelRoot != null)
            {
                if (canvasGroup == null) canvasGroup = panelRoot.GetComponent<CanvasGroup>();
                if (canvasGroup == null) canvasGroup = panelRoot.AddComponent<CanvasGroup>();
                panelRoot.SetActive(false);
            }

            if (continueButton != null) continueButton.onClick.AddListener(OnContinueClicked);
            if (skipButton != null) skipButton.onClick.AddListener(FinishStory);
        }

        public void StartStory(StorySequenceSO sequence, Action onComplete)
        {
            if (sequence == null || sequence.Slides == null || sequence.Slides.Count == 0)
            {
                onComplete?.Invoke();
                return;
            }

            _activeSequence = sequence;
            _onComplete = onComplete;
            _slideIndex = 0;

            if (panelRoot != null) panelRoot.SetActive(true);
            StartCoroutine(FadeInAndStartRoutine());
        }

        private IEnumerator FadeInAndStartRoutine()
        {
            _isTransitioning = true;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                float t = 0f;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Clamp01(t / Mathf.Max(0.01f, fadeDuration));
                    yield return null;
                }
                canvasGroup.alpha = 1f;
            }
            _isTransitioning = false;
            ShowCurrentSlide();
        }

        private void ShowCurrentSlide()
        {
            if (_activeSequence == null || _slideIndex >= _activeSequence.Slides.Count)
            {
                FinishStory();
                return;
            }

            StorySlide slide = _activeSequence.Slides[_slideIndex];
            if (titleText != null) titleText.text = slide.Title;
            if (speakerText != null) speakerText.text = slide.Speaker;
            if (slideCounterText != null) slideCounterText.text = $"{_slideIndex + 1} / {_activeSequence.Slides.Count}";

            if (slideImage != null)
            {
                slideImage.sprite = slide.SlideImage;
                slideImage.color = slide.SlideImage != null ? Color.white : slide.FallbackTint;
            }

            if (slide.VoiceOrSFX != null)
            {
                AudioManager.Instance?.PlaySFX(slide.VoiceOrSFX, 0.9f, 0f);
            }

            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            _typingCoroutine = StartCoroutine(TypeNarrativeRoutine(slide));
        }

        private IEnumerator TypeNarrativeRoutine(StorySlide slide)
        {
            _isTyping = true;
            string full = slide.NarrativeText ?? string.Empty;

            if (narrativeText != null)
            {
                narrativeText.text = string.Empty;
                float charDelay = 1f / Mathf.Max(10f, charactersPerSecond);
                for (int i = 0; i < full.Length; i++)
                {
                    narrativeText.text += full[i];
                    yield return new WaitForSecondsRealtime(charDelay);
                }
            }

            _isTyping = false;

            if (slide.AutoAdvanceSeconds > 0f)
            {
                yield return new WaitForSecondsRealtime(slide.AutoAdvanceSeconds);
                _slideIndex++;
                ShowCurrentSlide();
            }
        }

        private void OnContinueClicked()
        {
            if (_activeSequence == null || _isTransitioning) return;

            if (_isTyping)
            {
                if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
                _isTyping = false;
                if (narrativeText != null && _slideIndex < _activeSequence.Slides.Count)
                {
                    narrativeText.text = _activeSequence.Slides[_slideIndex].NarrativeText;
                }
                return;
            }

            _slideIndex++;
            ShowCurrentSlide();
        }

        private void FinishStory()
        {
            if (_isTransitioning) return;
            if (_typingCoroutine != null) StopCoroutine(_typingCoroutine);
            _isTyping = false;
            StartCoroutine(FadeOutAndFinishRoutine());
        }

        private IEnumerator FadeOutAndFinishRoutine()
        {
            _isTransitioning = true;
            if (canvasGroup != null)
            {
                float t = 0f;
                float startAlpha = canvasGroup.alpha;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, Mathf.Clamp01(t / Mathf.Max(0.01f, fadeDuration)));
                    yield return null;
                }
                canvasGroup.alpha = 0f;
            }

            if (panelRoot != null) panelRoot.SetActive(false);
            _isTransitioning = false;

            Action callback = _onComplete;
            _activeSequence = null;
            _onComplete = null;
            callback?.Invoke();
        }
    }
}
