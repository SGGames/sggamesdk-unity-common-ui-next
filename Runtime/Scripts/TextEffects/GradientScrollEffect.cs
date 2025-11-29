using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    public class GradientScrollEffect : MonoBehaviour
    {
        public float speed = 0.5f;
        public Vector2 offset = Vector2.zero;

        RawImage raw;

        void Awake() { raw = GetComponent<RawImage>(); }
        void Update()
        {
            if (raw == null) return;
            offset.x += Time.deltaTime * speed;
            raw.uvRect = new Rect(offset, raw.uvRect.size);
        }
    }
}
