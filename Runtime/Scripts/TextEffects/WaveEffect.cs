using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    public class WaveEffect : MonoBehaviour
    {
        public float amplitude = 5f;
        public float frequency = 1f;

        RectTransform rt;
        Vector3 start;

        void Awake()
        {
            rt = GetComponent<RectTransform>();
            if (rt != null) start = rt.localPosition;
        }

        void Update()
        {
            if (rt == null) return;
            var p = start;
            p.y += Mathf.Sin(Time.time * frequency) * amplitude;
            rt.localPosition = p;
        }
    }
}
