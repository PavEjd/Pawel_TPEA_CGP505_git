using System;
using System.Collections;
using System.Collections.Generic;
using DS.Enumerations;
using UnityEngine;

namespace DS.Data.Save
{
    [Serializable]
    public class DSystemNodeSaveData
    {
        [field:SerializeField] public string ID {get; set;}
        [field:SerializeField] public string Name {get; set;}
        [field:SerializeField] public string Text {get; set;}
        [field:SerializeField] public List<DSystemChoiceSaveData> Choices {get; set;}
        [field:SerializeField] public string GroupID {get; set;}
        [field:SerializeField] public DSystemDialogueType DialogueType {get; set;}
        [field:SerializeField] public Vector2 Position {get; set;}
    }
}
