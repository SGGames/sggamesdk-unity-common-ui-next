using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    /// <summary>
    /// TabGroup controls a collection of TabItem. Hook up TabItem.tabButton to call Select(index).
    /// </summary>
    public class TabGroup : MonoBehaviour
    {
        public List<TabItem> tabs = new List<TabItem>();
        public int activeIndex = 0;

        void Start()
        {
            Select(activeIndex);
            for (int i = 0; i < tabs.Count; i++)
            {
                int idx = i;
                if (tabs[i].tabButton != null)
                {
                    tabs[i].tabButton.onClick.AddListener(() => Select(idx));
                }
            }
        }

        public void Select(int index)
        {
            activeIndex = Mathf.Clamp(index, 0, tabs.Count - 1);
            for (int i = 0; i < tabs.Count; i++)
            {
                tabs[i].SetActive(i == activeIndex);
            }
        }
    }
}
