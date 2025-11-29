using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    [DisallowMultipleComponent]
    public class CardComponent : MonoBehaviour
    {
        public Image background;
        public bool useShadow = true;

        void Reset()
        {
            background = GetComponent<Image>();
        }
    }
}
