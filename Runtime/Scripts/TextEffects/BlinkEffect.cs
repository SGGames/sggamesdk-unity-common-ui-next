using UnityEngine;

namespace SGGame.CommonUINext
{
    public class BlinkEffect : MonoBehaviour
    {
        public float frequency = 2f;
        CanvasGroup cg;

        void Awake() { cg = GetComponent<CanvasGroup>(); if (cg == null) cg = gameObject.AddComponent<CanvasGroup>(); }
        void Update()
        {
            cg.alpha = Mathf.PingPong(Time.time * frequency, 1f);
        }
    }
}
