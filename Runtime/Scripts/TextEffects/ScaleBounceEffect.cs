using UnityEngine;

namespace SGGame.CommonUINext
{
    public class ScaleBounceEffect : MonoBehaviour
    {
        public float speed = 3f;
        public float amount = 0.1f;
        Vector3 baseScale;

        void Awake() => baseScale = transform.localScale;
        void Update()
        {
            var s = baseScale * (1f + Mathf.Abs(Mathf.Sin(Time.time * speed)) * amount);
            transform.localScale = s;
        }
    }
}
