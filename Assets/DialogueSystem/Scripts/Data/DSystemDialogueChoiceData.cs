using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DS.Data
{
    using ScriptableObjects;
    public class DSystemDialogueChoiceData
    {
        [field:SerializeField] public string Text {get;set;}
        [field:SerializeField] public DSystemDialogueObj NextDialogue{get;set;}


    }
}
