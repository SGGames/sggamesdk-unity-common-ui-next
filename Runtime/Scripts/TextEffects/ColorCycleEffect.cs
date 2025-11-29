using UnityEngine;
using UnityEngine.UI;
using System.Collections;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    public class ColorCycleEffect : MonoBehaviour
    {
        public Color[] colors;
        public float interval = 0.5f;

        Text txt;
        int cycleIndex = 0;

        void Awake()
        {
            txt = GetComponent<Text>();
        }

        void OnEnable()
        {
            if (colors == null || colors.Length == 0) return;
#if PRIME_TWEEN_INSTALLED
            // Use PrimeTween to cycle between first and second color then loop via simple restart
            StartCycleWithPrime();
#else
            StartCoroutine(Run());
#endif
        }

#if PRIME_TWEEN_INSTALLED
        void StartCycleWithPrime()
        {
            if (colors == null || colors.Length < 2) return;
            int next = (cycleIndex + 1) % colors.Length;
            var from = colors[cycleIndex];
            var to = colors[next];
            Tween.Custom(this, 0f, 1f, interval, (t, v) => txt.color = Color.Lerp(from, to, v));
            cycleIndex = next;
            Invoke(nameof(StartCycleWithPrime), interval);
        }
#endif

#if !PRIME_TWEEN_INSTALLED
        IEnumerator Run()
        {
            int i = 0;
            while (true)
            {
                txt.color = colors[i % colors.Length];
                i++;
                yield return new WaitForSeconds(interval);
            }
        }
#endif
    }
}
