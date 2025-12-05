using UnityEngine;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;

namespace DS.Elements
{
    using Windows;
    using Enumerations;
    using Utils;
    using Data.Save;

    public class DSystemMultiChoiceNode : DSystemNode
    {
        public override void Initialize(string nodeName,DSystemGraphView Dgraphview, Vector2 position)
        {
            base.Initialize(nodeName, Dgraphview, position);
            DialogueType = DSystemDialogueType.MultiChoice;
            DSystemChoiceSaveData choiceData = new DSystemChoiceSaveData()
            {
                Text = "New Choice"
            };

            Choices.Add(choiceData);
        }

        public override void Draw()
        {
            base.Draw();
            Button addChoiceButton = DialogueUtils.CreatButton("Add Choice", () =>
            {
                DSystemChoiceSaveData choiceData = new DSystemChoiceSaveData()
                {
                    Text = "New Choice"
                };

                Choices.Add(choiceData);
                Port choicePort = CreateChoicePort(choiceData);
                outputContainer.Add(choicePort);
            });
            addChoiceButton.AddToClassList("dsystem-node__button");
            mainContainer.Insert(1, addChoiceButton);


            foreach (DSystemChoiceSaveData choice in Choices)
            {
                Port choicePort = CreateChoicePort(choice);
                outputContainer.Add(choicePort);
            }
            RefreshExpandedState();
        }
        private Port CreateChoicePort(object userData)
        {
            Port choicePort = this.CreatePort();
            choicePort.userData = userData;
            DSystemChoiceSaveData choiceData = (DSystemChoiceSaveData)userData;
            Button deleteChoiceButton = DialogueUtils.CreatButton("X", () =>
            {
                if (Choices.Count==1)
                {
                    return;
                }
                if (choicePort.connected)
                {
                    graphView.DeleteElements(choicePort.connections);
                }
                Choices.Remove(choiceData);
                graphView.RemoveElement(choicePort);
            });
            deleteChoiceButton.AddToClassList("dsystem-node__button");
            TextField choiceTextField = DialogueUtils.CreateTextField(choiceData.Text, null, callback =>
            {
                choiceData.Text = callback.newValue;
            });
            choiceTextField.AddClasses("dsystem-node__textfield", "dsystem-node__filename-textfield", "dsystem-node__textfield_hidden");

            choicePort.Add(choiceTextField);
            choicePort.Add(deleteChoiceButton);
            return choicePort;
        }

    }
}
