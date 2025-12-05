using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DS.ScriptableObjects
{
    public class DSystemContainerObj : ScriptableObject
    {
        [field:SerializeField] public string FileName{get;set;}
        [field:SerializeField] public SerializableDictionary<DSystemDialogueGroupObj, List<DSystemDialogueObj>> DialogueGroups {get;set;}
        [field:SerializeField] public List<DSystemDialogueObj> UngroupedDialogues {get;set;}

        public void Initialize(string fileName)
        {
            FileName = fileName;
            DialogueGroups = new SerializableDictionary<DSystemDialogueGroupObj, List<DSystemDialogueObj>>();
            UngroupedDialogues = new List<DSystemDialogueObj>();
        }
        // public List<string> GetDialougeGroupNames()
        // {
        //     List<string> dialogueGroupsNames = new List<string>();
        //     Debug.Log("a");
        //     foreach (DSystemDialogueGroupObj dialogueGroup in DialogueGroups.Keys)
        //     {
        //         Debug.Log("b");
        //         dialogueGroupsNames.Add(dialogueGroup.GroupName);
        //         Debug.Log(dialogueGroupsNames.Count);
        //     }

        //     return dialogueGroupsNames;
        // }

    }
}
