using UnityEditor;
using UnityEngine.UIElements;
using UnityEditor.UIElements;
using System.IO;


namespace DS.Windows
{
    using Utils;
    public class DialogueEditorWindow : EditorWindow
    {
        private DSystemGraphView graphView;
        private readonly string defaultFName = "DialougeFileName";
        private static TextField fileNameTF;
        private Button saveButton;
        [MenuItem("Window/Dialogue System/Dialogue Graph")]
        public static void ShowExample()
        {
            GetWindow<DialogueEditorWindow>("Dialogue Graph");
        }
        private void OnEnable()
        {
            AddGraphView();
            AddToolbar();
            AddStyles();
        }


        public void EnableSave()
        {
            saveButton.SetEnabled(true);
        }
        public void DisableSave()
        {
            saveButton.SetEnabled(false);
        }
        private void AddToolbar()
        {
            Toolbar toolbar = new Toolbar();
            fileNameTF = DialogueUtils.CreateTextField(defaultFName, "File Name:", callback =>
            {
                fileNameTF.value = callback.newValue.RemoveSpecialCharacters().RemoveWhitespace();
            });
            saveButton = DialogueUtils.CreatButton("Save", () => Save());
            toolbar.Add(fileNameTF);
            toolbar.Add(saveButton);
            toolbar.AddStyleSheets("DialogueSystem/DSystemToolbarStyles.uss");
            rootVisualElement.Add(toolbar);
            Button ResetButton = DialogueUtils.CreatButton("Reset", () => ResetGraph());
            toolbar.Add(ResetButton);
            Button LoadButton = DialogueUtils.CreatButton("Load", () => Load());
            toolbar.Add(LoadButton);
        }
        //Save
        private void Save()
        {
            if (string.IsNullOrEmpty(fileNameTF.value))
            {
                EditorUtility.DisplayDialog("Invalid file name!", "Please insure valid file name (is not blank, contains special characters or white spaces)", "Okay");
                return;
            }
            DSystemIOUtils.Initialize(graphView, fileNameTF.value);

            DSystemIOUtils.Save();
            //Debug.Log("Saved");
        }
        private void Clear()
        {
            graphView.ClearGraph();
        }
        private void ResetGraph()
        {
            Clear();
            UpdateFileName(defaultFName);
        }
        public static void UpdateFileName(string newFN)
        {
            fileNameTF.value = newFN;
        }
        //Load
        private void Load()
        {
            string filePath = EditorUtility.OpenFilePanel("Dialogue Graphs", "Assets/Editor/DialogueSystem/Graphs", "asset");
            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }
            Clear();
            DSystemIOUtils.Initialize(graphView, Path.GetFileNameWithoutExtension(filePath));
            DSystemIOUtils.Load();
        }



        private void AddGraphView()
        {
            graphView = new DSystemGraphView(this);
            graphView.StretchToParentSize();
            rootVisualElement.Add(graphView);
        }
        private void AddStyles()
        {
            rootVisualElement.AddStyleSheets("DialogueSystem/DSystemVariables.uss");
        }
    }
}
