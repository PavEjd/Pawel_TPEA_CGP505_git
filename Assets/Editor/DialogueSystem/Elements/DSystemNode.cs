using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System;
using System.Linq;

namespace DS.Elements
{
    using Windows;
    using Enumerations;
    using Utils;
    using DS.Data.Save;

    public class DSystemNode : Node
    {
        public string ID { get; set; }
        public string DialogueName { get; set; }
        public List<DSystemChoiceSaveData> Choices { get; set; }
        public string Text { get; set; }
        public DSystemDialogueType DialogueType { get; set; }
        public DSystemGroup Group { get; set; }
        protected DSystemGraphView graphView;

        public virtual void Initialize(string nodeName, DSystemGraphView Dgraphview, Vector2 position)
        {
            ID = Guid.NewGuid().ToString();
            DialogueName = nodeName;
            Choices = new List<DSystemChoiceSaveData>();
            Text = "Dialogue Text.";
            SetPosition(new Rect(position, Vector2.zero));
            graphView = Dgraphview;

            mainContainer.AddToClassList(".dsystem-node__main-container");
            extensionContainer.AddToClassList("dsystem-node__extension-container");
            RefreshExpandedState();
        }
        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            evt.menu.AppendAction("Disconnect Inputs", actionEvent => unplugPorts(inputContainer));
            evt.menu.AppendAction("Disconnect Outputs", actionEvent => unplugPorts(outputContainer));
            base.BuildContextualMenu(evt);
        }
        public virtual void Draw()
        {
            TextField dialogueNameTextField = DialogueUtils.CreateTextField(DialogueName, null, callback =>
            {
                TextField target = (TextField)callback.target;
                target.value = callback.newValue.RemoveSpecialCharacters();
                if (string.IsNullOrEmpty(target.value))
                {
                    if (!string.IsNullOrEmpty(DialogueName))
                    {
                        ++graphView.RepatedNamesN;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(DialogueName))
                    {
                        --graphView.RepatedNamesN;
                    }
                }
                if (Group == null)
                {
                    graphView.RemoveUngroupNode(this);
                    DialogueName = target.value;
                    graphView.AddUngroupedNode(this);
                    return;
                }
                DSystemGroup cGroup = Group;
                graphView.RemoveGroupedNode(this, Group);
                DialogueName = callback.newValue;
                graphView.AddGroupedNode(this, cGroup);
            });
            dialogueNameTextField.AddClasses("dsystem-node__textfield", "dsystem-node__filename-textfield", "dsystem-node__textfield_hidden");
            titleContainer.Insert(0, dialogueNameTextField);

            Port inputPort = this.CreatePort("Dialogue Conntector", Orientation.Horizontal, Direction.Input, Port.Capacity.Multi);
            inputContainer.Add(inputPort);
            VisualElement customDataContainer = new VisualElement();
            customDataContainer.AddToClassList("dsystem-node__custom-container");

            Foldout textFoldout = DialogueUtils.CreateFoldout("Dialogue Text.");
            //TextField textTextField = DialogueUtils.CreateTextArea("abc");
            TextField textTextField = DialogueUtils.CreateTextArea(Text, null, callback =>
            {
                Text = callback.newValue;
            });
            textTextField.AddClasses("dsystem-node__textfield", "dsystem-node_quote-textfield");

            textFoldout.Add(textTextField);
            customDataContainer.Add(textFoldout);
            extensionContainer.Add(customDataContainer);

        }


        private void unplugPorts(VisualElement container)
        {
            foreach (Port port in container.Children())
            {
                if (!port.connected)
                {
                    continue;
                }
                graphView.DeleteElements(port.connections);
            }
        }
        public void unplugAll()
        {
            unplugPorts(inputContainer);
            unplugPorts(outputContainer);
        }
        public bool IsStartNode()
        {
            Port inputPort = (Port)inputContainer.Children().First();
            return !inputPort.connected;
        }

        public void SetErrorCol(Color colour)
        {
            mainContainer.style.backgroundColor = new Color(1, 0, 0, 1);
        }
        public void ResetCol()
        {
            mainContainer.style.backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.2f);
        }


    }
}
