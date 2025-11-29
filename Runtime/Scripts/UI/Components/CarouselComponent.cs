using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    public class CarouselComponent : MonoBehaviour
    {
        public RectTransform content;
        public float snapSpeed = 8f;
        public int currentIndex = 0;

        public void SnapTo(int index)
        {
            if (content == null) return;
            currentIndex = Mathf.Clamp(index, 0, content.childCount - 1);
#if PRIME_TWEEN_INSTALLED
            var target = content.GetChild(currentIndex) as RectTransform;
            if (target == null) return;
            var start = content.anchoredPosition;
            var targetPos = new Vector2(-target.anchoredPosition.x, content.anchoredPosition.y);
            // Use PrimeTween Custom to animate position
            Tween.Custom(this, 0f, 1f, 1f / snapSpeed, (t, v) => content.anchoredPosition = Vector2.Lerp(start, targetPos, Mathf.SmoothStep(0f,1f,v)), Ease.OutCubic);
#else
            StopAllCoroutines();
            StartCoroutine(SnapCoroutine());
#endif
        }

#if !PRIME_TWEEN_INSTALLED
        System.Collections.IEnumerator SnapCoroutine()
        {
            var target = content.GetChild(currentIndex) as RectTransform;
            if (target == null) yield break;
            var start = content.anchoredPosition;
            // This simple implementation centers the target on X
            var targetPos = new Vector2(-target.anchoredPosition.x, content.anchoredPosition.y);
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * snapSpeed;
                content.anchoredPosition = Vector2.Lerp(start, targetPos, Mathf.SmoothStep(0f,1f,t));
                yield return null;
            }
            content.anchoredPosition = targetPos;
        }
#endif
    }
}
