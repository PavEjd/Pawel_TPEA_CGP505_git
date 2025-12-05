using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DS.ScriptableObjects
{
    using Enumerations;
    using Data;
    public class DSystemDialogueObj : ScriptableObject
    {
        [field:SerializeField] public string DialogueName {get;set;}
        [field:SerializeField] [field: TextArea()] public string Text {get;set;}
        [field:SerializeField] public List<DSystemDialogueChoiceData> Choices {get;set;}
        [field:SerializeField] public DSystemDialogueType DialogueType {get;set;}
        [field:SerializeField] public bool IsStartingDialogue {get;set;}

        public void Initialize(string dialogueName, string text,List<DSystemDialogueChoiceData> choices,DSystemDialogueType dialogueType, bool isStartingDialogue)
        {
            DialogueName = dialogueName;
            Text = text;
            Choices = choices;
            DialogueType = dialogueType;
            IsStartingDialogue = isStartingDialogue;
        }
    }
}
