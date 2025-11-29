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
  /// Animates a numeric label from current to target value over duration.
  /// Supports legacy Text and TextMeshPro if available (detects at runtime).
  /// </summary>
  public class NumberLabel : MonoBehaviour
  {
    public float duration = 1f;
    public string format = "0";

    // optional starting value
    public float startValue = 0f;
    // when true, uses startValue as fixed target instead of current value
    public bool useFixedTarget = false;

    public float fixedTarget = 0f;

    public bool playOnAwake = false;

    Coroutine running;

    void Awake()
    {
      if (playOnAwake)
      {
        float target = useFixedTarget ? fixedTarget : startValue;
        PlayTo(target);
      }
    }

    public void PlayTo(float target)
    {
#if PRIME_TWEEN_INSTALLED
            // Use PrimeTween if available
            Tween.Custom(this, startValue, target, duration, (t, v) => ApplyValue(v));
#else
      if (running != null) StopCoroutine(running);
      running = StartCoroutine(AnimateNumber(startValue, target, duration));
#endif
    }

#if !PRIME_TWEEN_INSTALLED
    System.Collections.IEnumerator AnimateNumber(float from, float to, float dur)
    {
      float t = 0f;
      while (t < dur)
      {
        t += Time.deltaTime;
        float v = Mathf.Lerp(from, to, dur <= 0f ? 1f : t / dur);
        ApplyValue(v);
        yield return null;
      }
      ApplyValue(to);
      running = null;
    }
#endif

    void ApplyValue(float v)
    {
      var text = GetComponent<UnityEngine.UI.Text>();
      if (text != null)
      {
        text.text = v.ToString(format);
        return;
      }
#if TMP_PRESENT
            var tmp = GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.text = v.ToString(format);
                return;
            }
#else
      // Try to find TMP at runtime to avoid compile error when TMP not present
      var tmpRT = GetComponent("TMPro.TMP_Text");
      if (tmpRT != null)
      {
        var tprop = tmpRT.GetType().GetProperty("text");
        if (tprop != null) tprop.SetValue(tmpRT, v.ToString(format), null);
        return;
      }
#endif
    }
  }
}
