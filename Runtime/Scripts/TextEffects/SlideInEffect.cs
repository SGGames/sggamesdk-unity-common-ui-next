using UnityEngine;
using System.Collections;

namespace SGGame.CommonUINext
{
    public class SlideInEffect : MonoBehaviour
    {
        public float duration = 0.4f;
        public Vector2 offset = new Vector2(-200f, 0f);

        RectTransform rt;
        Vector2 start;

        void Awake()
        {
            rt = GetComponent<RectTransform>();
            if (rt != null) start = rt.anchoredPosition;
        }

        void OnEnable()
        {
                #if PRIME_TWEEN_INSTALLED
                if (rt != null)
                {
                    var from = start + offset;
                    Tween.Custom(this, from.x, start.x, duration, (t, v) => {
                        var ap = rt.anchoredPosition;
                        ap.x = v;
                        rt.anchoredPosition = ap;
                    });
                }
                #else
                if (rt != null) StartCoroutine(Run());
                #endif
        }

            #if !PRIME_TWEEN_INSTALLED
            IEnumerator Run()
            {
                var from = start + offset;
                float t = 0f;
                while (t < duration)
                {
                    t += Time.deltaTime;
                    rt.anchoredPosition = Vector2.Lerp(from, start, t / duration);
                    yield return null;
                }
                rt.anchoredPosition = start;
            }
            #endif
    }
}
