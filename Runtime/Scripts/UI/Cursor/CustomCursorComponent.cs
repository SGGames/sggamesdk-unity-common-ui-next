using UnityEngine;
using UnityEngine.EventSystems;

namespace SGGame.CommonUINext
{
    /// <summary>
    /// Simple custom cursor component. When enabled, hides system cursor and shows a sprite at mouse position.
    /// </summary>
    public class CustomCursorComponent : MonoBehaviour
    {
        public Texture2D cursorTexture;
        public Vector2 hotspot = Vector2.zero;
        public bool useHardwareCursor = true;
        public GameObject cursorSpritePrefab;

        GameObject cursorInstance;

        void OnEnable()
        {
            if (useHardwareCursor && cursorTexture != null)
            {
                Cursor.SetCursor(cursorTexture, hotspot, CursorMode.Auto);
            }
            else
            {
                Cursor.visible = false;
                if (cursorSpritePrefab != null)
                {
                    cursorInstance = Instantiate(cursorSpritePrefab, transform);
                }
            }
        }

        void OnDisable()
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Cursor.visible = true;
            if (cursorInstance != null) Destroy(cursorInstance);
        }

        void Update()
        {
            if (cursorInstance != null)
            {
                Vector3 pos = Input.mousePosition;
                cursorInstance.transform.position = pos;
            }
        }
    }
}
