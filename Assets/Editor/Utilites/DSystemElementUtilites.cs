using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace DS.Utils
{
    using Elements;
    public static class DialogueUtils
    {
        public static TextField CreateTextField(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChnaged = null)
        {
            TextField textField = new TextField()
            {
              value = value,
              label = label
            };
            if (onValueChnaged != null)
            {
                textField.RegisterValueChangedCallback(onValueChnaged);
            }
            return textField;
        }
        public static TextField CreateTextArea(string value = null, string label = null, EventCallback<ChangeEvent<string>> onValueChnaged = null)
        {
            TextField textArea = CreateTextField(value,label, onValueChnaged);
            textArea.multiline = true;
            return textArea;
        }
        public static Foldout CreateFoldout(string title, bool collapsed = false)
        {
            Foldout foldout = new Foldout()
            {
                text = title,
                value = !collapsed
            };
            return foldout;
            
        }
        public static Button CreatButton(string txt, Action onClick = null)
        {
            Button button = new Button(onClick)
            {
                text = txt
            };
            
            return button;
        }

        public static Port CreatePort(this DSystemNode node, string pName = "", Orientation orient = Orientation.Horizontal, Direction direct = Direction.Output, Port.Capacity cap = Port.Capacity.Single)
        {
            Port port = node.InstantiatePort(orient, direct, cap, typeof(bool));
            port.portName = pName;
            return port;
        }
    }
}
