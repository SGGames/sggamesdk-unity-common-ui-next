using UnityEngine;

namespace SGGame.CommonUINext
{
    public class WobbleEffect : MonoBehaviour
    {
        public float speed = 2f;
        public float magnitude = 5f;
        Vector3 orig;

        void Awake() => orig = transform.localPosition;
        void Update()
        {
            var p = orig;
            p.x += Mathf.Sin(Time.time * speed) * magnitude;
            p.y += Mathf.Cos(Time.time * speed * 1.2f) * magnitude * 0.5f;
            transform.localPosition = p;
        }
    }
}
