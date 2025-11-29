using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace SGGame.CommonUINext
{
  /// <summary>
  /// Provides quick UI tween presets (MoveIn/Out, FadeIn/Out).
  /// Tries to use PrimeTween via reflection if available; otherwise falls back to simple coroutines.
  /// </summary>
  public class UITweenComponent : MonoBehaviour
  {
    public enum Preset
    {
      MoveIn, MoveOut, FadeIn, FadeOut,
      Giggle, Shake, Jump, Twist, Rotate, PulseScale, Bounce, Wobble, Spin, Flash,
      Pop, Swing, Flip, Float, Jiggle, FlipScale, RubberBand, Skew, Stretch,
      Collapse, Expand
    }

    public enum Direction { Left, Right, Top, Bottom, Center, Custom }

    public enum EaseType { Linear, OutCubic, InOutCubic, InQuad, OutQuad }

    [Header("Basic")]
    public float duration = 0.35f;
    public Preset preset = Preset.FadeIn;
    Vector2 initialAnchored;

    [Header("Move")]
    public Direction fromDirection = Direction.Left;
    public Direction toDirection = Direction.Center;
    public float moveDistance = 300f;
    public Transform pivotTransform;
    public Transform anchorTransform;

    [Header("Behavior")]
    public bool loop = false;
    public bool pingPong = false;
  public bool playOnAwake = false;
  public float delayStart = 0f;
    public EaseType easeType = EaseType.Linear;

    [Header("Effects")]
    public float amplitude = 10f;
    public float frequency = 6f;

    void Awake()
    {
      var rt = GetComponent<RectTransform>();
      if (rt != null) initialAnchored = rt.anchoredPosition;
      if (playOnAwake)
      {
        Play();
      }
    }

    public void Play()
    {
      // start after delayStart if specified
      if (delayStart > 0f)
      {
        StopAllCoroutines();
        StartCoroutine(DelayedPlayCoroutine(delayStart));
      }
      else
      {
        InternalPlay();
      }
    }

    IEnumerator DelayedPlayCoroutine(float delay)
    {
      float t = 0f;
      while (t < delay)
      {
        t += Time.deltaTime;
        yield return null;
      }
      InternalPlay();
    }

    void InternalPlay()
    {
#if PRIME_TWEEN_INSTALLED
      // Use PrimeTween Tween.Custom for a value tween and map the value to the desired property per preset.
      var rtComp = GetComponent<RectTransform>();
      var cgComp = GetComponent<CanvasGroup>();
      if (cgComp == null) cgComp = gameObject.AddComponent<CanvasGroup>();

      // helper: compute offset vector for direction
      Vector2 DirectionToOffset(Direction dir)
      {
        if (rtComp == null) return Vector2.zero;
        switch (dir)
        {
          case Direction.Left: return new Vector2(-moveDistance, 0f);
          case Direction.Right: return new Vector2(moveDistance, 0f);
          case Direction.Top: return new Vector2(0f, moveDistance);
          case Direction.Bottom: return new Vector2(0f, -moveDistance);
          case Direction.Center: return Vector2.zero;
          default: return Vector2.zero;
        }
      }

      // map our EaseType to PrimeTween.Ease
      PrimeTween.Ease MapEase(EaseType e)
      {
        switch (e)
        {
          case EaseType.OutCubic: return PrimeTween.Ease.OutCubic;
          case EaseType.InOutCubic: return PrimeTween.Ease.InOutCubic;
          case EaseType.InQuad: return PrimeTween.Ease.InQuad;
          case EaseType.OutQuad: return PrimeTween.Ease.OutQuad;
          default: return PrimeTween.Ease.Linear;
        }
      }

      // helper to apply looping/pingpong
      void ApplyLoops(PrimeTween.Tween tw)
      {
        if (tw == null) return;
        if (loop) tw.SetLoops(-1, pingPong ? PrimeTween.LoopType.Yoyo : PrimeTween.LoopType.Restart);
        else if (pingPong) tw.SetLoops(1, PrimeTween.LoopType.Yoyo);
      }

      // Main preset dispatch
      switch (preset)
      {
        case Preset.FadeIn:
        {
          float fromA = 0f;
          float toA = 1f;
          var tween = PrimeTween.Tween.Custom(this, fromA, toA, duration, (t, v) => cgComp.alpha = v, MapEase(easeType));
          ApplyLoops(tween);
          return;
        }

        case Preset.FadeOut:
        {
          float fromA = 1f;
          float toA = 0f;
          var tween = PrimeTween.Tween.Custom(this, fromA, toA, duration, (t, v) => cgComp.alpha = v, MapEase(easeType));
          ApplyLoops(tween);
          return;
        }

        case Preset.MoveInFromLeft:
        {
          if (rtComp == null) return;
          var from = (Vector2)initialAnchored + DirectionToOffset(Direction.Left);
          var to = initialAnchored;
          var tween = PrimeTween.Tween.Custom(this,
              from.x,
              to.x,
              duration,
              (t, v) =>
              {
                var ap = rtComp.anchoredPosition;
                ap.x = v;
                rtComp.anchoredPosition = ap;
              },
              MapEase(easeType));
          ApplyLoops(tween);
          return;
        }

        case Preset.MoveOutToLeft:
        {
          if (rtComp == null) return;
          var from = initialAnchored;
          var to = (Vector2)initialAnchored + DirectionToOffset(Direction.Left);
          var tween = PrimeTween.Tween.Custom(this,
              from.x,
              to.x,
              duration,
              (t, v) =>
              {
                var ap = rtComp.anchoredPosition;
                ap.x = v;
                rtComp.anchoredPosition = ap;
              },
              MapEase(easeType));
          ApplyLoops(tween);
          return;
        }

        case Preset.Shake:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) => { rtComp.anchoredPosition = start + UnityEngine.Random.insideUnitCircle * amplitude * (1f - v); },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Jiggle:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float ph = v * frequency * 2f * Mathf.PI;
                rtComp.anchoredPosition = start + new Vector2(Mathf.Sin(ph), 0f) * amplitude * (1f - v);
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Giggle:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float ph = v * frequency * 2f * Mathf.PI;
                rtComp.anchoredPosition = start + new Vector2(Mathf.Sin(ph), Mathf.Sin(ph * 0.5f)) * (amplitude * 0.5f) * (1f - v);
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Wobble:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float ph = v * frequency * 2f * Mathf.PI;
                rtComp.anchoredPosition = start + new Vector2(Mathf.Sin(ph) * amplitude * (1f - v), Mathf.Sin(ph * 0.5f) * amplitude * 0.5f * (1f - v));
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Jump:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float h = Mathf.Sin(v * Mathf.PI) * amplitude;
                rtComp.anchoredPosition = start + new Vector2(0f, h);
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Twist:
        {
          var tr = transform;
          var startRot = tr.localEulerAngles.z;
          var tw = PrimeTween.Tween.Custom(this, startRot, startRot + 60f, duration, (t, v) => { var e = tr.localEulerAngles; e.z = v; tr.localEulerAngles = e; }, MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Rotate:
        {
          var tr = transform;
          var startRot = tr.localEulerAngles.z;
          var tw = PrimeTween.Tween.Custom(this, startRot, startRot + 45f, duration, (t, v) => { var e = tr.localEulerAngles; e.z = v; tr.localEulerAngles = e; }, MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Spin:
        {
          var tr = transform;
          var startRot = tr.localEulerAngles.z;
          var tw = PrimeTween.Tween.Custom(this, startRot, startRot + 360f, duration, (t, v) => { var e = tr.localEulerAngles; e.z = v; tr.localEulerAngles = e; }, MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.PulseScale:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float s = 1f + Mathf.Sin(v * Mathf.PI) * amplitude * 0.01f;
                tr.localScale = startScale * s;
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Pop:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float s = 1f + Mathf.Pow(v, 0.3f) * amplitude * 0.01f;
                tr.localScale = startScale * s;
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Bounce:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float h = Mathf.Abs(Mathf.Sin(v * Mathf.PI * 2f)) * amplitude * (1f - v * 0.5f);
                rtComp.anchoredPosition = start + new Vector2(0f, h);
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.RubberBand:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tw = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float s = 1f + Mathf.Sin(v * Mathf.PI * 4f) * amplitude * 0.02f * (1f - v);
                tr.localScale = startScale * s;
              },
              MapEase(easeType));
          ApplyLoops(tw);
          return;
        }

        case Preset.Flash:
        {
          var twf = PrimeTween.Tween.Custom(this, 0f, 1f, duration, (t, v) => cgComp.alpha = v, MapEase(easeType));
          ApplyLoops(twf);
          return;
        }

        case Preset.Float:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var twf = PrimeTween.Tween.Custom(this,
              -amplitude,
              amplitude,
              duration,
              (t, v) => rtComp.anchoredPosition = start + new Vector2(0f, Mathf.Sin(v * Mathf.PI * 2f) * amplitude),
              MapEase(easeType));
          ApplyLoops(twf);
          return;
        }

        case Preset.Swing:
        {
          var tr = transform;
          var start = tr.localEulerAngles.z;
          var tws = PrimeTween.Tween.Custom(this, -amplitude, amplitude, duration, (t, v) => { var e = tr.localEulerAngles; e.z = Mathf.Lerp(-amplitude, amplitude, v); tr.localEulerAngles = e; }, MapEase(easeType));
          ApplyLoops(tws);
          return;
        }

        case Preset.Jiggle:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var twj = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) => { rtComp.anchoredPosition = start + UnityEngine.Random.insideUnitCircle * (amplitude * 0.5f) * (1f - v); },
              MapEase(easeType));
          ApplyLoops(twj);
          return;
        }

        case Preset.Giggle:
        {
          if (rtComp == null) return;
          var start = rtComp.anchoredPosition;
          var twg = PrimeTween.Tween.Custom(this,
              0f,
              1f,
              duration,
              (t, v) =>
              {
                float ph = v * frequency * 2f * Mathf.PI;
                rtComp.anchoredPosition = start + new Vector2(Mathf.Sin(ph) * amplitude * 0.5f, Mathf.Sin(ph * 0.7f) * amplitude * 0.3f);
              },
              MapEase(easeType));
          ApplyLoops(twg);
          return;
        }

        case Preset.FlipScale:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var twfsc = PrimeTween.Tween.Custom(this, 1f, -1f, duration, (t, v) => { tr.localScale = new Vector3(v * startScale.x, startScale.y, startScale.z); }, MapEase(easeType));
          ApplyLoops(twfsc);
          return;
        }

        case Preset.Skew:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tws = PrimeTween.Tween.Custom(this, 0f, amplitude, duration, (t, v) => { tr.localScale = new Vector3(startScale.x * (1f + v * 0.01f), startScale.y * (1f - v * 0.01f), startScale.z); }, MapEase(easeType));
          ApplyLoops(tws);
          return;
        }

        case Preset.Stretch:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tws = PrimeTween.Tween.Custom(this, 1f, 1f + amplitude * 0.01f, duration, (t, v) => { tr.localScale = new Vector3(v, startScale.y, startScale.z); }, MapEase(easeType));
          ApplyLoops(tws);
          return;
        }

        case Preset.Collapse:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tws = PrimeTween.Tween.Custom(this, startScale.y, 0f, duration, (t, v) => { var s = tr.localScale; s.y = v; tr.localScale = s; }, MapEase(easeType));
          ApplyLoops(tws);
          return;
        }

        case Preset.Expand:
        {
          var tr = transform;
          var startScale = tr.localScale;
          var tws = PrimeTween.Tween.Custom(this, 0f, startScale.y, duration, (t, v) => { var s = tr.localScale; s.y = v; tr.localScale = s; }, MapEase(easeType));
          ApplyLoops(tws);
          return;
        }

        case Preset.Flip:
        {
          var tr = transform;
          var start = tr.localEulerAngles.y;
          var twfl = PrimeTween.Tween.Custom(this, start, start + 180f, duration, (t, v) => { var e = tr.localEulerAngles; e.y = v; tr.localEulerAngles = e; }, MapEase(easeType));
          ApplyLoops(twfl);
          return;
        }
      }
#else

#endif
    }
  }
}
