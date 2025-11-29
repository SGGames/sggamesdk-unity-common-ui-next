using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SGGame.CommonUINext
{
    /// <summary>
    /// A simple table component that contains rows (RectTransforms). Use RowComponent to represent each row.
    /// The Table will automatically clear and rebuild rows from a template when using Populate.
    /// </summary>
    [DisallowMultipleComponent]
    public class Table : MonoBehaviour
    {
        public RectTransform content;
        public GameObject rowTemplate;
        public VerticalLayoutGroup layout;

        List<GameObject> rows = new List<GameObject>();

        void Reset()
        {
            layout = GetComponent<VerticalLayoutGroup>();
            content = GetComponent<RectTransform>();
        }

        /// <summary>
        /// Populate the table with a list of strings (one cell per row). Replace with a model binding approach as needed.
        /// </summary>
        public void Populate(List<string> values)
        {
            Clear();
            if (rowTemplate == null) return;
            foreach (var v in values)
            {
                var go = Instantiate(rowTemplate, content);
                go.SetActive(true);
                var rc = go.GetComponent<RowComponent>();
                if (rc != null) rc.SetText(v);
                rows.Add(go);
            }
        }

        public void Clear()
        {
            foreach (var r in rows) if (r != null) DestroyImmediate(r);
            rows.Clear();
        }
    }
}
