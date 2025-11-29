using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridComponent : MonoBehaviour
    {
        public GridLayoutGroup grid;

        void Reset()
        {
            grid = GetComponent<GridLayoutGroup>();
        }
    }
}
