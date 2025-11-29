using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace SGGame.CommonUINext
{
    public class NotificationPanel : MonoBehaviour
    {
        public RectTransform content;
        public GameObject notificationPrefab;
        public int maxNotifications = 5;

        Queue<GameObject> pool = new Queue<GameObject>();

        public void Notify(string message)
        {
            if (notificationPrefab == null || content == null) return;
            var go = Instantiate(notificationPrefab, content);
            var txt = go.GetComponentInChildren<Text>();
            if (txt != null) txt.text = message;
            pool.Enqueue(go);
            if (pool.Count > maxNotifications)
            {
                var old = pool.Dequeue();
                Destroy(old);
            }
        }
    }
}
