using UnityEngine;
using System.Collections.Generic;

namespace SGGame.CommonUINext.Samples
{
    // Small helper to demonstrate populating a Table at runtime
    public class SampleSceneSetup : MonoBehaviour
    {
        public SGG.Common.Table table;

        void Start()
        {
            if (table != null)
            {
                table.Populate(new List<string> { "Row A", "Row B", "Row C" });
            }
        }
    }
}
