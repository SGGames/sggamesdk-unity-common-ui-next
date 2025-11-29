using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    public class TabItem : MonoBehaviour
    {
        public Button tabButton;
        public GameObject content;

        public void SetActive(bool active)
        {
            if (content != null) content.SetActive(active);
            if (tabButton != null) tabButton.interactable = !active;
        }
    }
}
