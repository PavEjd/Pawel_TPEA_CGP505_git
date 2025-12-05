using System;
using System.Collections;
using System.Collections.Generic;
using Codice.Client.Common;
using UnityEngine;

namespace DS.Data.Save
{
    [Serializable]
    public class DSystemGroupSaveData
    {
        [field:SerializeField] public string ID {get; set;}
        [field:SerializeField] public string Name {get; set;}
        [field:SerializeField] public Vector2 Position {get; set;}
    }
}
