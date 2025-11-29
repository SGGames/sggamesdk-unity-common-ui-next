using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_2019_1_OR_NEWER
using UnityEditor.SceneManagement;
#endif

namespace SGGame.CommonUINext.Editor
{
    public class QuickUIEditor : EditorWindow
    {
        // Settings
        static bool createInsideSelected = true;
        static bool selectNewObject = true;
        static Font defaultFont;
    // New settings
    static bool useTMPForSG = false;
    static bool fillParentSize = false;
    static bool copySize = false;
    static float copyWidth = 160f;
    static float copyHeight = 30f;

        Vector2 scroll;

        [MenuItem("SGGame/Tools/Quick UI Editor")]
        public static void ShowWindow()
        {
            var w = GetWindow<QuickUIEditor>("Quick UI");
            w.minSize = new Vector2(350, 400);
        }

        void OnEnable()
        {
            // Try to load a default font from project if not set
            if (defaultFont == null)
            {
                var guids = AssetDatabase.FindAssets("t:Font");
                if (guids.Length > 0)
                {
                    defaultFont = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }
        }

        void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
                GUILayout.Label("Elements", EditorStyles.boldLabel);
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(new GUIContent("🔘 Button"))) CreateElement("Button");
                if (GUILayout.Button(new GUIContent("🖼️ Image"))) CreateElement("Image");
                if (GUILayout.Button(new GUIContent("📄 Panel"))) CreateElement("Panel");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(new GUIContent("📜 ScrollView"))) CreateElement("ScrollView");
                if (GUILayout.Button(new GUIContent("⌨️ InputField"))) CreateElement("InputField");
                if (GUILayout.Button(new GUIContent("🔽 Dropdown"))) CreateElement("Dropdown");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(new GUIContent("🔧 Scrollbar"))) CreateElement("Scrollbar");
                if (GUILayout.Button(new GUIContent("🎚️ Slider"))) CreateElement("Slider");
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(new GUIContent("🔤 Text"))) CreateElement("Text");
                if (GUILayout.Button(new GUIContent("🅿️ Text (TMP)"))) CreateElement("TextTMP");
                EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            GUILayout.Label("Layouts", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Horizontal Layout")) CreateLayout("Horizontal");
            if (GUILayout.Button("Vertical Layout")) CreateLayout("Vertical");
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            GUILayout.Label("Settings", EditorStyles.boldLabel);
            createInsideSelected = EditorGUILayout.ToggleLeft("Create inside current selected object", createInsideSelected);
            selectNewObject = EditorGUILayout.ToggleLeft("Select newly created object", selectNewObject);
            defaultFont = (Font)EditorGUILayout.ObjectField("Default Font", defaultFont, typeof(Font), false);
            EditorGUILayout.Space();
            GUILayout.Label("Quick UI Settings", EditorStyles.boldLabel);
            useTMPForSG = EditorGUILayout.ToggleLeft("Use TextMeshPro for SG components", useTMPForSG);
            fillParentSize = EditorGUILayout.ToggleLeft("Fill parent size (stretch)", fillParentSize);
            copySize = EditorGUILayout.ToggleLeft("Copy size from selected if present", copySize);
            EditorGUILayout.BeginHorizontal();
            copyWidth = EditorGUILayout.FloatField("Width", copyWidth);
            copyHeight = EditorGUILayout.FloatField("Height", copyHeight);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            GUILayout.Label("Advanced UI", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add SG Common UI")) AddSGCommonUI();
            if (GUILayout.Button("Add SG Tween")) AddSGTween();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Table")) AddSGTable();
            if (GUILayout.Button("Add Tab Group")) AddSGTabGroup();
            if (GUILayout.Button("Add Carousel")) AddSGCarousel();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Card")) AddSGCard();
            if (GUILayout.Button("Add Dialog")) AddSGDialog();
            if (GUILayout.Button("Add Alert")) AddSGAlert();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Notification Panel")) AddSGNotificationPanel();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space();
            GUILayout.Label("Alignment (multi-select)", EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Left")) AlignSelected(AlignMode.Left);
            if (GUILayout.Button("Center")) AlignSelected(AlignMode.Center);
            if (GUILayout.Button("Right")) AlignSelected(AlignMode.Right);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Top")) AlignSelected(AlignMode.Top);
            if (GUILayout.Button("Middle")) AlignSelected(AlignMode.Middle);
            if (GUILayout.Button("Bottom")) AlignSelected(AlignMode.Bottom);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndScrollView();
        }

        enum AlignMode { Left, Center, Right, Top, Middle, Bottom }

        void AlignSelected(AlignMode mode)
        {
            var objs = Selection.gameObjects;
            if (objs == null || objs.Length < 2) return;
            Undo.RecordObjects(objs, "Align UI");
            // Use first selected as reference
            var refRect = objs[0].GetComponent<RectTransform>();
            if (refRect == null) return;
            for (int i = 1; i < objs.Length; i++)
            {
                var r = objs[i].GetComponent<RectTransform>();
                if (r == null) continue;
                Vector2 ap = r.anchoredPosition;
                switch (mode)
                {
                    case AlignMode.Left: ap.x = refRect.anchoredPosition.x; break;
                    case AlignMode.Center: ap.x = refRect.anchoredPosition.x; break;
                    case AlignMode.Right: ap.x = refRect.anchoredPosition.x; break;
                    case AlignMode.Top: ap.y = refRect.anchoredPosition.y; break;
                    case AlignMode.Middle: ap.y = refRect.anchoredPosition.y; break;
                    case AlignMode.Bottom: ap.y = refRect.anchoredPosition.y; break;
                }
                r.anchoredPosition = ap;
            }
            EditorSceneManager.MarkAllScenesDirty();
        }

        void AddSGCommonUI()
        {
            var go = CreateEmpty("SG_CommonUI", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            // Add Image + Card component
            go.AddComponent<UnityEngine.UI.Image>();
            go.AddComponent<SGGame.CommonUINext.CardComponent>();
            CreateTextChild(go, "Title", "Card Title");
            CreateTextChild(go, "Body", "Card body text");
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGTween()
        {
            var go = CreateEmpty("SG_Tween");
            go.AddComponent<SGGame.CommonUINext.UITweenComponent>();
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGTable()
        {
            var go = CreateEmpty("SG_Table", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var table = go.AddComponent<SGGame.CommonUINext.Table>();
            // Content
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(go.transform, false);
            table.content = content.GetComponent<RectTransform>();
            // Row template
            var rowTpl = new GameObject("RowTemplate", typeof(RectTransform));
            rowTpl.transform.SetParent(go.transform, false);
            rowTpl.SetActive(false);
            var rc = rowTpl.AddComponent<SGGame.CommonUINext.RowComponent>();
            var cell = CreateTextChild(rowTpl, "Cell0", "Row");
            rc.cells = new UnityEngine.UI.Text[] { cell.GetComponent<UnityEngine.UI.Text>() };
            table.rowTemplate = rowTpl;
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGTabGroup()
        {
            var go = CreateEmpty("SG_TabGroup", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var tg = go.AddComponent<SGGame.CommonUINext.TabGroup>();
            var tabs = new GameObject("Tabs", typeof(RectTransform)); tabs.transform.SetParent(go.transform, false);
            var contents = new GameObject("Contents", typeof(RectTransform)); contents.transform.SetParent(go.transform, false);
            // Sample tab
            var tabItem = new GameObject("Tab0", typeof(RectTransform)); tabItem.transform.SetParent(tabs.transform, false);
            var btn = tabItem.AddComponent<UnityEngine.UI.Button>();
            CreateTextChild(tabItem, "Label", "Tab 0");
            var contentPanel = new GameObject("Content0", typeof(RectTransform)); contentPanel.transform.SetParent(contents.transform, false);
            var tabItemComp = tabItem.AddComponent<SGGame.CommonUINext.TabItem>();
            tabItemComp.tabButton = btn;
            tabItemComp.content = contentPanel;
            tg.tabs = new System.Collections.Generic.List<SGGame.CommonUINext.TabItem> { tabItemComp };
            tg.activeIndex = 0;
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGCarousel()
        {
            var go = CreateEmpty("SG_Carousel", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var comp = go.AddComponent<SGGame.CommonUINext.CarouselComponent>();
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(UnityEngine.UI.Mask), typeof(UnityEngine.UI.Image));
            viewport.transform.SetParent(go.transform, false);
            var content = new GameObject("Content", typeof(RectTransform)); content.transform.SetParent(viewport.transform, false);
            comp.content = content.GetComponent<RectTransform>();
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGCard()
        {
            var go = CreateEmpty("SG_Card", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            go.AddComponent<SGGame.CommonUINext.CardComponent>();
            go.AddComponent<UnityEngine.UI.Image>();
            CreateTextChild(go, "Title", "Card Title");
            CreateTextChild(go, "Body", "Card body text");
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGDialog()
        {
            var go = CreateEmpty("SG_Dialog", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var dlg = go.AddComponent<SGGame.CommonUINext.DialogComponent>();
            var header = CreateTextChild(go, "Header", "Dialog Title");
            var body = CreateTextChild(go, "Body", "Dialog body text");
            var btnGO = new GameObject("CloseButton", typeof(RectTransform)); btnGO.transform.SetParent(go.transform, false);
            var btn = btnGO.AddComponent<UnityEngine.UI.Button>();
            CreateTextChild(btnGO, "Label", "Close");
            dlg.titleText = header.GetComponent<UnityEngine.UI.Text>();
            dlg.bodyText = body.GetComponent<UnityEngine.UI.Text>();
            dlg.closeButton = btn;
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGAlert()
        {
            var go = CreateEmpty("SG_Alert", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var alert = go.AddComponent<SGGame.CommonUINext.AlertComponent>();
            var txt = CreateTextChild(go, "Message", "Alert message");
            alert.messageText = txt.GetComponent<UnityEngine.UI.Text>();
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddSGNotificationPanel()
        {
            var go = CreateEmpty("SG_NotificationPanel", fillParentSize, new Vector2(copyWidth, copyHeight), copySize);
            var np = go.AddComponent<SGGame.CommonUINext.NotificationPanel>();
            var content = new GameObject("Content", typeof(RectTransform)); content.transform.SetParent(go.transform, false);
            np.content = content.GetComponent<RectTransform>();
            var notif = new GameObject("NotificationPrefab", typeof(RectTransform));
            var notifText = CreateTextChild(notif, "Text", "Notice");
            notif.SetActive(false);
            np.notificationPrefab = notif;
            if (selectNewObject) Selection.activeGameObject = go;
        }

        void AddComponentByName(GameObject go, string fullTypeName)
        {
            // Attempt to find type in the SGGame.CommonUINext.UI assembly first, then globally
            var t = Type.GetType(fullTypeName + ", SGGame.CommonUINext.UI") ?? Type.GetType(fullTypeName);
            if (t != null)
            {
                go.AddComponent(t);
            }
            else
            {
                Debug.LogWarning($"Type '{fullTypeName}' not found. Ensure the assembly is compiled and referenced.");
            }
        }

        GameObject CreateEmpty(string name, bool fillParent = false, Vector2? size = null, bool copyFromSelection = false)
        {
            GameObject parent = null;
            if (createInsideSelected && Selection.activeGameObject != null)
                parent = Selection.activeGameObject;
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null)
            {
                go.transform.SetParent(parent.transform, false);
            }
            else
            {
                // If there's a Canvas in the scene, parent to it (use new API when available)
#if UNITY_2023_1_OR_NEWER
                var canv = UnityEngine.Object.FindAnyObjectByType<Canvas>();
#else
                var canv = UnityEngine.Object.FindObjectOfType<Canvas>();
#endif
                if (canv != null) go.transform.SetParent(canv.transform, false);
            }
            var rt = go.GetComponent<RectTransform>();
            // copy size from selection
            if (copyFromSelection && Selection.activeGameObject != null)
            {
                var selRt = Selection.activeGameObject.GetComponent<RectTransform>();
                if (selRt != null)
                {
                    rt.sizeDelta = selRt.sizeDelta;
                    rt.anchorMin = selRt.anchorMin;
                    rt.anchorMax = selRt.anchorMax;
                    rt.anchoredPosition = selRt.anchoredPosition;
                }
                else if (size.HasValue)
                {
                    rt.sizeDelta = size.Value;
                }
            }
            else if (fillParent)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
            }
            else if (size.HasValue)
            {
                rt.sizeDelta = size.Value;
            }

            if (selectNewObject) Selection.activeGameObject = go;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }

        void CreateLayout(string type)
        {
            var go = CreateEmpty(type + " Layout");
            if (type == "Horizontal")
                go.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
            else
                go.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
        }

        void CreateElement(string type)
        {
            GameObject go = null;
            switch (type)
            {
                case "Button":
                    go = CreateUIElement("Button", typeof(UnityEngine.UI.Button), true);
                    break;
                case "Image":
                    go = CreateUIElement("Image", typeof(UnityEngine.UI.Image), true);
                    break;
                case "Panel":
                    go = CreateUIElement("Panel", typeof(UnityEngine.UI.Image), true);
                    break;
                case "Scrollbar":
                    go = CreateUIElement("Scrollbar", typeof(UnityEngine.UI.Scrollbar), true);
                    break;
                case "Slider":
                    go = CreateUIElement("Slider", typeof(UnityEngine.UI.Slider), true);
                    break;
                case "Text":
                    go = CreateUIElement("Text", typeof(UnityEngine.UI.Text), true);
                    var t = go.GetComponent<UnityEngine.UI.Text>();
                    if (t != null && defaultFont != null) t.font = defaultFont;
                    break;
                case "TextTMP":
                    // Try to create TMP text if available
                    var tmpType = System.Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro");
                    if (tmpType != null)
                    {
                        go = CreateUIElement("Text (TMP)", tmpType, true);
                    }
                    else
                    {
                        // fallback to legacy text
                        go = CreateUIElement("Text", typeof(UnityEngine.UI.Text), true);
                    }
                    break;
            }
            if (go != null && selectNewObject) Selection.activeGameObject = go;
        }

        GameObject CreateUIElement(string name, System.Type componentType, bool sizeToDefault)
        {
            var go = CreateEmpty(name);
            go.AddComponent(componentType);
            var rt = go.GetComponent<RectTransform>();
            if (sizeToDefault)
            {
                rt.sizeDelta = new Vector2(160, 30);
            }
            return go;
        }

        GameObject CreateTextChild(GameObject parent, string name, string text)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent.transform, false);
            // Create Text or TMP depending on settings and availability
            if (useTMPForSG)
            {
                var tmpType = System.Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro");
                if (tmpType != null)
                {
                    go.AddComponent(tmpType);
                    // Try to set text property via reflection
                    var comp = go.GetComponent(tmpType);
                    var prop = tmpType.GetProperty("text");
                    if (prop != null) prop.SetValue(comp, text);
                    return go;
                }
            }
            var t = go.AddComponent<UnityEngine.UI.Text>();
            t.text = text;
            if (defaultFont != null) t.font = defaultFont;
            return go;
        }
    }
}
