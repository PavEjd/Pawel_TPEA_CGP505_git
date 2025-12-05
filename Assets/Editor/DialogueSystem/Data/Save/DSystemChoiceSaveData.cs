using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DS.Data.Save
{
    [Serializable]
    public class DSystemChoiceSaveData
    {
        [field:SerializeField] public string Text {get; set;}
        [field:SerializeField] public string NodeID{get; set;}
    }
}
