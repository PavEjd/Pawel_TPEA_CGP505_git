using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor.Experimental.GraphView;

namespace DS.Elements
{
    using Windows;
    using Enumerations;
    using Utils;
    using Data.Save;

    public class DSystemSingleChoiceNode : DSystemNode
    {
        public override void Initialize(string nodeName,DSystemGraphView Dgraphview, Vector2 position)
        {
            base.Initialize(nodeName, Dgraphview,position);
            DialogueType = DSystemDialogueType.SingleChoice;
            DSystemChoiceSaveData choiceData = new DSystemChoiceSaveData()
            {
                Text = "Next Dialogue"
            };

            Choices.Add(choiceData);
        }

        public override void Draw()
        {
            base.Draw();
            foreach (DSystemChoiceSaveData choice in Choices)
            {
                Port choicePort = this.CreatePort(choice.Text);
                choicePort.userData = choice;
                //choicePort.portName = choice;
                outputContainer.Add(choicePort);
            }
            RefreshExpandedState();
        }
    }
}
