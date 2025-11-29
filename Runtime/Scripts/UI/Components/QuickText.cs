using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif
#if TMP_PRESENT
using TMPro;
#endif

namespace SGGame.CommonUINext
{
    /// <summary>
    /// Simple quick text behaviour: play enter animation, optional auto-fade after seconds.
    /// Works with legacy Text and TMP (soft detection).
    /// </summary>
    public class QuickText : MonoBehaviour
    {
        public float fadeInTime = 0.2f;
        public float fadeOutTime = 0.4f;
        public float visibleSeconds = 2f;

        CanvasGroup cg;

        void Awake()
        {
            cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        }

        void OnEnable()
        {
            Play();
        }

        public void Play()
        {
#if PRIME_TWEEN_INSTALLED
            // Use PrimeTween for in/out fades
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0f;
            Tween.Custom(this, 0f, 1f, fadeInTime, (t, v) => cg.alpha = v);
            if (visibleSeconds > 0f)
            {
                // Schedule fade out after fadeInTime + visibleSeconds
                CancelInvoke(nameof(TriggerFadeOut));
                Invoke(nameof(TriggerFadeOut), fadeInTime + visibleSeconds);
            }
#else
            StopAllCoroutines();
            StartCoroutine(Run());
#endif
        }

#if PRIME_TWEEN_INSTALLED
        void TriggerFadeOut()
        {
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            Tween.Custom(this, 1f, 0f, fadeOutTime, (t, v) => cg.alpha = v);
        }
#else
        System.Collections.IEnumerator Run()
        {
            yield return Fade(0f, 1f, fadeInTime);
            if (visibleSeconds > 0f)
            {
                yield return new WaitForSeconds(visibleSeconds);
                yield return Fade(1f, 0f, fadeOutTime);
            }
        }

        System.Collections.IEnumerator Fade(float from, float to, float dur)
        {
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(from, to, dur <= 0f ? 1f : t / dur);
                yield return null;
            }
            cg.alpha = to;
        }
#endif
    }
}
