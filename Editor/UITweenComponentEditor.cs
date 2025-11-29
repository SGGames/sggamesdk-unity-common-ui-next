using System;
using UnityEditor;
using UnityEngine;

namespace SGGame.CommonUINext.Editor
{
  [CustomEditor(typeof(SGGame.CommonUINext.UITweenComponent))]
  public class UITweenComponentEditor : UnityEditor.Editor
  {
    static bool s_previewing = false;
    static SGGame.CommonUINext.UITweenComponent s_targetComp;
    static double s_lastTime;
    static float s_elapsed;
    static float s_duration;
    static float s_delay;
    // play-in-playmode scheduling
    static string s_playTargetHierarchyPath;
    static string s_playTargetScenePath;

    // trajectory debug
    static System.Collections.Generic.List<Vector3> s_trajPoints = new System.Collections.Generic.List<Vector3>();
    static bool s_showTrajectory = false;

    // backup
    static Vector3 s_origScale;
    static Vector2 s_origAnchored;
    static float s_origAlpha;

    public override void OnInspectorGUI()
    {
      DrawDefaultInspector();

      EditorGUILayout.Space();
      EditorGUILayout.BeginHorizontal();
      if (GUILayout.Button("Preview"))
      {
        StartPreview((SGGame.CommonUINext.UITweenComponent)target);
      }
      if (GUILayout.Button("Stop Preview"))
      {
        StopPreview();
      }
      if (GUILayout.Button("Play (Play Mode)"))
      {
        var comp = (SGGame.CommonUINext.UITweenComponent)target;
        // If we're already in play mode, call Play directly.
        if (EditorApplication.isPlaying)
        {
          comp.Play();
        }
        else
        {
          // Start Play Mode and schedule a call to Play once play mode begins.
          SchedulePlayInPlayMode(comp);
        }
      }
      if (GUILayout.Button("Debug Trajectory"))
      {
        ComputeAndShowTrajectory((SGGame.CommonUINext.UITweenComponent)target);
      }
      if (GUILayout.Button("Clear Trajectory"))
      {
        ClearTrajectory();
      }
      EditorGUILayout.EndHorizontal();

      if (s_previewing && s_targetComp == (SGGame.CommonUINext.UITweenComponent)target)
      {
        EditorGUILayout.HelpBox("Preview running... Stop to restore values.", MessageType.Info);
      }
    }

    static void SchedulePlayInPlayMode(SGGame.CommonUINext.UITweenComponent comp)
    {
      if (comp == null) return;
      var go = comp.gameObject;
      s_playTargetHierarchyPath = GetHierarchyPath(go.transform);
      s_playTargetScenePath = go.scene.path;

      // subscribe
      EditorApplication.playModeStateChanged += OnPlayModeStateChangedForPlay;
      // enter play mode
      EditorApplication.isPlaying = true;
    }

    static void OnPlayModeStateChangedForPlay(PlayModeStateChange state)
    {
      if (state == PlayModeStateChange.EnteredPlayMode)
      {
        // try to find the object by hierarchy path in the loaded scene
        var rootObjs = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var root in rootObjs)
        {
          var found = FindByHierarchyPath(root.transform, s_playTargetHierarchyPath);
          if (found != null)
          {
            var comp = found.GetComponent<SGGame.CommonUINext.UITweenComponent>();
            if (comp != null)
            {
              comp.Play();
            }
            break;
          }
        }
        // cleanup
        EditorApplication.playModeStateChanged -= OnPlayModeStateChangedForPlay;
        s_playTargetHierarchyPath = null;
        s_playTargetScenePath = null;
      }
    }

    static string GetHierarchyPath(Transform t)
    {
      if (t == null) return null;
      var parts = new System.Collections.Generic.List<string>();
      while (t != null)
      {
        parts.Add(t.name);
        t = t.parent;
      }
      parts.Reverse();
      return string.Join("/", parts.ToArray());
    }

    static Transform FindByHierarchyPath(Transform root, string path)
    {
      if (root == null || string.IsNullOrEmpty(path)) return null;
      var segments = path.Split('/');
      if (segments.Length == 0) return null;
      if (root.name != segments[0]) return null;
      Transform current = root;
      for (int i = 1; i < segments.Length; i++)
      {
        var child = current.Find(segments[i]);
        if (child == null) return null;
        current = child;
      }
      return current;
    }

    static void StartPreview(SGGame.CommonUINext.UITweenComponent comp)
    {
      StopPreview();
      if (comp == null) return;
      s_targetComp = comp;
      s_previewing = true;
      // account for delayStart
      s_delay = comp.delayStart;
      s_elapsed = -s_delay;
      s_duration = Mathf.Max(0.01f, comp.duration) + s_delay;
      s_lastTime = EditorApplication.timeSinceStartup;

      var rt = comp.GetComponent<RectTransform>();
      s_origScale = comp.transform.localScale;
      s_origAnchored = rt != null ? rt.anchoredPosition : Vector2.zero;
      var cg = comp.GetComponent<CanvasGroup>();
      s_origAlpha = cg != null ? cg.alpha : 1f;

      EditorApplication.update += EditorUpdate;
      SceneView.RepaintAll();
    }

    static void StopPreview()
    {
      if (!s_previewing) return;
      EditorApplication.update -= EditorUpdate;
      if (s_targetComp != null)
      {
        // restore
        s_targetComp.transform.localScale = s_origScale;
        var rt = s_targetComp.GetComponent<RectTransform>();
        if (rt != null) rt.anchoredPosition = s_origAnchored;
        var cg = s_targetComp.GetComponent<CanvasGroup>();
        if (cg != null) cg.alpha = s_origAlpha;
        EditorUtility.SetDirty(s_targetComp);
      }
      s_targetComp = null;
      s_previewing = false;
      SceneView.RepaintAll();
    }

    static void EditorUpdate()
    {
      if (!s_previewing || s_targetComp == null)
      {
        StopPreview();
        return;
      }

      double now = EditorApplication.timeSinceStartup;
      float dt = (float)(now - s_lastTime);
      s_lastTime = now;
      s_elapsed += dt;

      var comp = s_targetComp;
      float t = s_duration <= 0f ? 1f : Mathf.Clamp01((s_elapsed - s_delay) / Mathf.Max(0.0001f, comp.duration));

      // only apply preview after delay
      if (s_elapsed >= 0f)
      {
        ApplyPreview(comp, t);
      }

      if (s_elapsed >= s_duration && !comp.loop)
      {
        StopPreview();
      }
      SceneView.RepaintAll();
    }

    static void ApplyPreview(SGGame.CommonUINext.UITweenComponent comp, float t)
    {
      var rt = comp.GetComponent<RectTransform>();
      var cg = comp.GetComponent<CanvasGroup>();
      if (cg == null) cg = comp.gameObject.AddComponent<CanvasGroup>();

      switch (comp.preset)
      {
        case SGGame.CommonUINext.UITweenComponent.Preset.FadeIn:
          cg.alpha = Mathf.Lerp(0f, 1f, t);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.FadeOut:
          cg.alpha = Mathf.Lerp(1f, 0f, t);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.MoveIn:
          if (rt != null)
          {
            var from = s_origAnchored + new Vector2(-comp.moveDistance, 0f);
            rt.anchoredPosition = Vector2.Lerp(from, s_origAnchored, t);
          }
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.MoveOut:
          if (rt != null)
          {
            var to = s_origAnchored + new Vector2(-comp.moveDistance, 0f);
            rt.anchoredPosition = Vector2.Lerp(s_origAnchored, to, t);
          }
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Shake:
          if (rt != null) rt.anchoredPosition = s_origAnchored + UnityEngine.Random.insideUnitCircle * comp.amplitude * (1f - t);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Jiggle:
          if (rt != null)
          {
            float ph = t * comp.frequency * 2f * Mathf.PI;
            rt.anchoredPosition = s_origAnchored + new Vector2(Mathf.Sin(ph), 0f) * comp.amplitude * (1f - t);
          }
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Giggle:
          if (rt != null)
          {
            float ph = t * comp.frequency * 2f * Mathf.PI;
            rt.anchoredPosition = s_origAnchored + new Vector2(Mathf.Sin(ph), Mathf.Sin(ph * 0.5f)) * (comp.amplitude * 0.5f) * (1f - t);
          }
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.PulseScale:
          comp.transform.localScale = s_origScale * (1f + Mathf.Sin(t * Mathf.PI) * comp.amplitude * 0.01f);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Pop:
          comp.transform.localScale = s_origScale * (1f + Mathf.Pow(t, 0.3f) * comp.amplitude * 0.01f);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Bounce:
          if (rt != null) rt.anchoredPosition = s_origAnchored + new Vector2(0f, Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2f)) * comp.amplitude * (1f - t * 0.5f));
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Flash:
          cg.alpha = Mathf.Lerp(0f, 1f, t);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Float:
          if (rt != null) rt.anchoredPosition = s_origAnchored + new Vector2(0f, Mathf.Sin(t * Mathf.PI * 2f) * comp.amplitude);
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Rotate:
          comp.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(0f, 45f, t));
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Spin:
          comp.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Lerp(0f, 360f, t));
          break;
        case SGGame.CommonUINext.UITweenComponent.Preset.Flip:
          comp.transform.localEulerAngles = new Vector3(0f, Mathf.Lerp(0f, 180f, t), 0f);
          break;
        default:
          // generic: small scale pulse
          comp.transform.localScale = s_origScale * (1f + Mathf.Sin(t * Mathf.PI) * comp.amplitude * 0.005f);
          break;
      }

      EditorUtility.SetDirty(comp);
    }

    // ----- Trajectory debug and drawing -----
    static void ComputeAndShowTrajectory(SGGame.CommonUINext.UITweenComponent comp)
    {
      ClearTrajectory();
      if (comp == null) return;
      var rt = comp.GetComponent<RectTransform>();
      float total = comp.delayStart + Mathf.Max(0.0001f, comp.duration);
      float step = 0.1f;
      for (float time = 0f; time <= total + 0.0001f; time += step)
      {
        float posT = Mathf.Clamp01((time - comp.delayStart) / Mathf.Max(0.0001f, comp.duration));
        Vector3 worldPos = Vector3.zero;
        Vector2 anchored = s_origAnchored;
        switch (comp.preset)
        {
          case SGGame.CommonUINext.UITweenComponent.Preset.MoveIn:
            anchored = Vector2.Lerp(s_origAnchored + new Vector2(-comp.moveDistance, 0f), s_origAnchored, posT);
            break;
          case SGGame.CommonUINext.UITweenComponent.Preset.MoveOut:
            anchored = Vector2.Lerp(s_origAnchored, s_origAnchored + new Vector2(-comp.moveDistance, 0f), posT);
            break;
          case SGGame.CommonUINext.UITweenComponent.Preset.Bounce:
            anchored = s_origAnchored + new Vector2(0f, Mathf.Abs(Mathf.Sin(posT * Mathf.PI * 2f)) * comp.amplitude * (1f - posT * 0.5f));
            break;
          case SGGame.CommonUINext.UITweenComponent.Preset.Jump:
            anchored = s_origAnchored + new Vector2(0f, Mathf.Sin(posT * Mathf.PI) * comp.amplitude);
            break;
          case SGGame.CommonUINext.UITweenComponent.Preset.Float:
            anchored = s_origAnchored + new Vector2(0f, Mathf.Sin(posT * Mathf.PI * 2f) * comp.amplitude);
            break;
          case SGGame.CommonUINext.UITweenComponent.Preset.Shake:
          case SGGame.CommonUINext.UITweenComponent.Preset.Jiggle:
          case SGGame.CommonUINext.UITweenComponent.Preset.Giggle:
          case SGGame.CommonUINext.UITweenComponent.Preset.Wobble:
            float ph = posT * comp.frequency * 2f * Mathf.PI;
            anchored = s_origAnchored + new Vector2(Mathf.Sin(ph) * comp.amplitude * (1f - posT), Mathf.Sin(ph * 0.5f) * comp.amplitude * 0.5f * (1f - posT));
            break;
          default:
            anchored = s_origAnchored;
            break;
        }

        if (rt != null)
        {
          worldPos = rt.TransformPoint(new Vector3(anchored.x, anchored.y, 0f));
        }
        else
        {
          worldPos = comp.transform.position + (Vector3)anchored;
        }
        s_trajPoints.Add(worldPos);
      }

      s_showTrajectory = s_trajPoints.Count > 1;
      if (s_showTrajectory)
      {
        SceneView.duringSceneGui += OnSceneGUI;
        SceneView.RepaintAll();
      }
    }

    static void ClearTrajectory()
    {
      s_trajPoints.Clear();
      s_showTrajectory = false;
      SceneView.duringSceneGui -= OnSceneGUI;
      SceneView.RepaintAll();
    }

    static void OnSceneGUI(SceneView sv)
    {
      if (!s_showTrajectory || s_trajPoints == null || s_trajPoints.Count == 0) return;
      Handles.color = Color.cyan;
      for (int i = 0; i < s_trajPoints.Count - 1; i++)
      {
        Handles.DrawAAPolyLine(3f, new Vector3[] { s_trajPoints[i], s_trajPoints[i + 1] });
        Handles.DotHandleCap(0, s_trajPoints[i], Quaternion.identity, 4f, EventType.Repaint);
      }
      // last point
      Handles.DotHandleCap(0, s_trajPoints[s_trajPoints.Count - 1], Quaternion.identity, 4f, EventType.Repaint);
    }
  }
}
