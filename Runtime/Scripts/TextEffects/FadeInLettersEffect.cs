using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    public class FadeInLettersEffect : MonoBehaviour
    {
        public float interval = 0.05f;

        Text text;

        void Awake()
        {
            text = GetComponent<Text>();
        }

        void OnEnable()
        {
#if PRIME_TWEEN_INSTALLED
            if (text == null) return;
            var full = text.text;
            float duration = full.Length * interval;
            text.text = "";
            Tween.Custom(this, 0f, full.Length, duration, (t, v) => {
                int len = Mathf.FloorToInt(v);
                text.text = full.Substring(0, Mathf.Clamp(len, 0, full.Length));
            });
#else
            if (text != null)
                StartCoroutine(Run());
#endif
        }

#if !PRIME_TWEEN_INSTALLED
        IEnumerator Run()
        {
            var full = text.text;
            text.text = "";
            foreach (var c in full)
            {
                text.text += c;
                yield return new WaitForSeconds(interval);
            }
        }
#endif
    }
}
