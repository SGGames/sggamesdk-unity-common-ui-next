using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace SGGame.CommonUINext
{
    public class LetterColorEffect : MonoBehaviour
    {
        public Color color = Color.red;
        public float interval = 0.1f;
        Text txt;

        void Awake() { txt = GetComponent<Text>(); }
        void OnEnable() { if (txt != null) StartCoroutine(Run()); }

        IEnumerator Run()
        {
            var s = txt.text;
            txt.text = "";
            for (int i = 0; i < s.Length; i++)
            {
                txt.text = s.Substring(0, i) + "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + s[i] + "</color>" + s.Substring(i+1);
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
