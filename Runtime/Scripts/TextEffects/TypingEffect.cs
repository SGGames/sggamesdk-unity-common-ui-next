using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    public class TypingEffect : MonoBehaviour
    {
        public float charInterval = 0.05f;
        public bool playOnEnable = true;

        string fullText;
        Text legacyText;

        void Awake()
        {
            legacyText = GetComponent<Text>();
            if (legacyText != null) fullText = legacyText.text;
        }

        void OnEnable()
        {
            if (playOnEnable) StartTyping();
        }

        public void StartTyping()
        {
#if PRIME_TWEEN_INSTALLED
            if (legacyText == null) return;
            float duration = fullText.Length * charInterval;
            Tween.Custom(this, 0f, fullText.Length, duration, (t, v) => {
                int len = Mathf.RoundToInt(v);
                legacyText.text = fullText.Substring(0, Mathf.Clamp(len, 0, fullText.Length));
            });
#else
            StopAllCoroutines();
            StartCoroutine(Run());
#endif
        }

#if !PRIME_TWEEN_INSTALLED
        IEnumerator Run()
        {
            if (legacyText == null) yield break;
            legacyText.text = "";
            for (int i = 0; i <= fullText.Length; i++)
            {
                legacyText.text = fullText.Substring(0, i);
                yield return new WaitForSeconds(charInterval);
            }
        }
#endif
    }
}
