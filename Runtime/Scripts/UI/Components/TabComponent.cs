using UnityEngine;
using UnityEngine.UI;

// TabComponent was replaced by TabGroup + TabItem for richer behaviour.
// Kept this file as a compatibility shim that will delegate to TabGroup if present.
namespace SGGame.CommonUINext
{
    public class TabComponent : MonoBehaviour
    {
        public int activeIndex = 0;

        public void SetActive(int index)
        {
            // Use reflection to call TabGroup.Select if present to avoid compile-order/asmdef issues.
            var groupObj = GetComponent("TabGroup");
            if (groupObj != null)
            {
                var m = groupObj.GetType().GetMethod("Select");
                if (m != null)
                {
                    m.Invoke(groupObj, new object[] { index });
                    return;
                }
            }

            activeIndex = index;
            for (int i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i).gameObject;
                child.SetActive(i == index);
            }
        }
    }
}
