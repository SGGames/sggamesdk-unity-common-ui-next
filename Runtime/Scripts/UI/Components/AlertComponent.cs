using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    [DisallowMultipleComponent]
    public class AlertComponent : MonoBehaviour
    {
        public Text messageText;
        public float displaySeconds = 2f;

        public void Show(string message)
        {
            if (messageText != null) messageText.text = message;
            gameObject.SetActive(true);
            CancelInvoke(nameof(Hide));
#if PRIME_TWEEN_INSTALLED
            // keep visible then fade out
            Invoke(nameof(TriggerFadeOut), displaySeconds);
#else
            Invoke(nameof(Hide), displaySeconds);
#endif
        }

#if PRIME_TWEEN_INSTALLED
        void TriggerFadeOut()
        {
            var cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            Tween.Custom(this, 1f, 0f, 0.4f, (t, v) => cg.alpha = v);
            Invoke(nameof(Hide), 0.45f);
        }
#endif

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
