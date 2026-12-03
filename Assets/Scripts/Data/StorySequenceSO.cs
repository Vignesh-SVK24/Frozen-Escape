using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrozenEscape.Data
{
    [Serializable]
    public class StorySlide
    {
        public string Title = "Chapter";
        public string Speaker = "Narrator";
        [TextArea(3, 6)]
        public string NarrativeText;
        public Sprite SlideImage;
        public Color FallbackTint = new Color(0.12f, 0.22f, 0.38f, 1f);
        public AudioClip VoiceOrSFX;
        public float AutoAdvanceSeconds = 0f; // 0 = wait for player Continue
    }

    [CreateAssetMenu(fileName = "StorySequence", menuName = "Frozen Escape/Story Sequence")]
    public class StorySequenceSO : ScriptableObject
    {
        public string SequenceId = "intro_level1";
        public AudioClip SequenceBGM;
        public List<StorySlide> Slides = new List<StorySlide>();
    }
}
