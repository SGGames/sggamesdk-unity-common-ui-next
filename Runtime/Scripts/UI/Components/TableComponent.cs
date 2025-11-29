using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    /// <summary>
    /// Lightweight table that lays out rows (children) using a VerticalLayoutGroup.
    /// Each child can be considered a row. Extend to add headers, columns mapping, etc.
    /// </summary>
    [RequireComponent(typeof(VerticalLayoutGroup))]
    public class TableComponent : MonoBehaviour
    {
        public VerticalLayoutGroup layout;

        void Reset()
        {
            layout = GetComponent<VerticalLayoutGroup>();
        }
    }
}
