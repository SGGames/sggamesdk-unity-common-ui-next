using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    [DisallowMultipleComponent]
    public class ColumnComponent : MonoBehaviour
    {
        public RectTransform columnRect;
        public VerticalLayoutGroup layout;

        void Reset()
        {
            columnRect = GetComponent<RectTransform>();
            layout = GetComponent<VerticalLayoutGroup>();
        }
    }
}
