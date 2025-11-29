using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    [DisallowMultipleComponent]
    public class RowComponent : MonoBehaviour
    {
        public Text[] cells;

        public void SetText(string text)
        {
            if (cells != null && cells.Length > 0)
                cells[0].text = text;
        }
    }
}
