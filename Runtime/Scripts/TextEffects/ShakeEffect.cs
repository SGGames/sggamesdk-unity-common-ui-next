using UnityEngine;

namespace SGGame.CommonUINext
{
    public class ShakeEffect : MonoBehaviour
    {
        public float magnitude = 5f;
        public float frequency = 25f;

        Vector3 orig;

        void Awake() => orig = transform.localPosition;
        void OnDisable() => transform.localPosition = orig;

        void Update()
        {
            transform.localPosition = orig + (Vector3)Random.insideUnitCircle * Mathf.Sin(Time.time * frequency) * magnitude * 0.1f;
        }
    }
}
