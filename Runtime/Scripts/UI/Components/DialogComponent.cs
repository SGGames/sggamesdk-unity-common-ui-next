using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    [DisallowMultipleComponent]
    public class DialogComponent : MonoBehaviour
    {
        public Text titleText;
        public Text bodyText;
        public Button closeButton;

        void Reset()
        {
            titleText = GetComponentInChildren<Text>();
        }

        public void Show(string title, string body)
        {
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
#if PRIME_TWEEN_INSTALLED
            // Fade out with PrimeTween then disable
            var cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            Tween.Custom(this, cg.alpha, 0f, 0.25f, (t, v) => cg.alpha = v);
            // schedule disable shortly after
            Invoke(nameof(DisableSelf), 0.3f);
#else
            gameObject.SetActive(false);
#endif
        }

        void DisableSelf() => gameObject.SetActive(false);
    }
}
