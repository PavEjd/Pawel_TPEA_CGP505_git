using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace DS.Data.Error
{
    using Elements;

    public class DSystemGroupErrorData
    {
        public DSystemErrorData ErrorData {get; set;}
        public List<DSystemGroup> Groups {get; set;}

        public DSystemGroupErrorData()
        {
            ErrorData = new DSystemErrorData();
            Groups = new List<DSystemGroup>();
        }
    }
}
