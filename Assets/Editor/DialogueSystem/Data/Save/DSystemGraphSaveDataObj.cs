using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DS.Data.Save
{
    public class DSystemGraphSaveDataObj : ScriptableObject
    {
        [field:SerializeField] public string FileName {get; set;}
        [field:SerializeField] public List<DSystemGroupSaveData> Groups {get; set;}
        [field:SerializeField] public List<DSystemNodeSaveData> Nodes {get; set;}
        [field:SerializeField] public List<string> OldGroupNames {get; set;}
        [field:SerializeField] public List<string> OldUngroupedNames {get; set;}
        [field:SerializeField] public SerializableDictionary<string, List<string>> OldGroupNodeNames {get; set;}

        public void Initialize(string fileName)
        {
            FileName = fileName;

            Groups = new List<DSystemGroupSaveData>();
            Nodes = new List<DSystemNodeSaveData>();
        }
    }
}
