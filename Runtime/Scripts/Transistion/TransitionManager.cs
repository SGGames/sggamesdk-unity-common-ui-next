using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if PRIME_TWEEN_INSTALLED
using PrimeTween;
#endif

namespace SGGame.CommonUINext
{
    /// <summary>
    /// TransitionManager provides various transition effects between UI/Scenes.
    /// This is a lightweight manager that uses an Image overlay + optional shader properties.
    /// </summary>
    public class TransitionManager : MonoBehaviour
    {
        public enum TransitionType
        {
            Fade,
            SlideLeft,
            SlideRight,
            WipeHorizontal,
            WipeVertical,
            ZoomIn,
            ZoomOut,
            CircleReveal,
            NoiseDissolve,
            Glitch
        }

        public Image overlayImage;

        void EnsureOverlay()
        {
            if (overlayImage == null)
            {
                var go = new GameObject("TransitionOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(transform, false);
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
                overlayImage = go.GetComponent<Image>();
                overlayImage.raycastTarget = false;
            }
        }

        public void Play(TransitionType type, float duration = 0.6f, Action onComplete = null)
        {
            EnsureOverlay();
#if PRIME_TWEEN_INSTALLED
            switch (type)
            {
                case TransitionType.Fade:
                    overlayImage.color = new Color(0,0,0,0);
                    Tween.Custom(this, 0f, 1f, duration, (t,v)=> overlayImage.color = new Color(0,0,0,v)).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.SlideLeft:
                    // animate overlay RectTransform anchor or material offset
                    var rt = overlayImage.rectTransform;
                    var start = rt.anchoredPosition;
                    Tween.Custom(this, start.x, start.x - rt.rect.width, duration, (t,v)=> { var ap = rt.anchoredPosition; ap.x = v; rt.anchoredPosition = ap; }).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.SlideRight:
                    var rtR = overlayImage.rectTransform;
                    var s2 = rtR.anchoredPosition;
                    Tween.Custom(this, s2.x, s2.x + rtR.rect.width, duration, (t,v)=> { var ap = rtR.anchoredPosition; ap.x = v; rtR.anchoredPosition = ap; }).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.WipeHorizontal:
                    // use fill amount if using Image.Type = Filled
                    overlayImage.type = Image.Type.Filled;
                    overlayImage.fillMethod = Image.FillMethod.Horizontal;
                    overlayImage.fillAmount = 0f;
                    Tween.Custom(this, 0f, 1f, duration, (t,v)=> overlayImage.fillAmount = v).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.WipeVertical:
                    overlayImage.type = Image.Type.Filled;
                    overlayImage.fillMethod = Image.FillMethod.Vertical;
                    overlayImage.fillAmount = 0f;
                    Tween.Custom(this, 0f, 1f, duration, (t,v)=> overlayImage.fillAmount = v).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.ZoomIn:
                    var rtz = overlayImage.rectTransform;
                    rtz.localScale = Vector3.one * 2f;
                    Tween.Custom(this, 2f, 1f, duration, (t,v)=> rtz.localScale = Vector3.one * v).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.ZoomOut:
                    var rtz2 = overlayImage.rectTransform;
                    rtz2.localScale = Vector3.one;
                    Tween.Custom(this, 1f, 2f, duration, (t,v)=> rtz2.localScale = Vector3.one * v).OnComplete(()=> onComplete?.Invoke());
                    break;
                case TransitionType.CircleReveal:
                    // requires a specialized shader/material with '_Cutoff' property
                    var mat = overlayImage.material;
                    if (mat != null && mat.HasProperty("_Cutoff"))
                    {
                        mat.SetFloat("_Cutoff", 1f);
                        Tween.Custom(this, 1f, 0f, duration, (t,v)=> mat.SetFloat("_Cutoff", v)).OnComplete(()=> onComplete?.Invoke());
                    }
                    else onComplete?.Invoke();
                    break;
                case TransitionType.NoiseDissolve:
                    var matN = overlayImage.material;
                    if (matN != null && matN.HasProperty("_Threshold"))
                    {
                        matN.SetFloat("_Threshold", 1f);
                        Tween.Custom(this, 1f, 0f, duration, (t,v)=> matN.SetFloat("_Threshold", v)).OnComplete(()=> onComplete?.Invoke());
                    }
                    else onComplete?.Invoke();
                    break;
                case TransitionType.Glitch:
                    // Simulate glitch via quick shakes
                    var rtgl = overlayImage.rectTransform;
                    Tween.Custom(this, 0f, 1f, duration, (t,v)=> rtgl.anchoredPosition = UnityEngine.Random.insideUnitCircle * 10f).OnComplete(()=> { rtgl.anchoredPosition = Vector2.zero; onComplete?.Invoke(); });
                    break;
            }
#else
            // No PrimeTween - do a simple cross-fade using coroutine
            StartCoroutine(PlayFallback(type, duration, onComplete));
#endif
        }

#if !PRIME_TWEEN_INSTALLED
        System.Collections.IEnumerator PlayFallback(TransitionType type, float duration, Action onComplete)
        {
            EnsureOverlay();
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                overlayImage.color = new Color(0, 0, 0, t / duration);
                yield return null;
            }
            overlayImage.color = Color.black;
            onComplete?.Invoke();
        }
#endif
    }
}
