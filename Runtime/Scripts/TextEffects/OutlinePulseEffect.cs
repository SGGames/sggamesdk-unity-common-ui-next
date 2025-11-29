using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace SGGame.CommonUINext
{
    public class OutlinePulseEffect : MonoBehaviour
    {
        public float speed = 2f;
        public float maxEffect = 1f;
        Outline outline;

        void Awake()
        {
            outline = GetComponent<Outline>();
            if (outline == null) outline = gameObject.AddComponent<Outline>();
        }

        void Update()
        {
            var v = (Mathf.Sin(Time.time * speed) * 0.5f + 0.5f) * maxEffect;
            outline.effectDistance = new Vector2(v, v);
        }
    }
}
