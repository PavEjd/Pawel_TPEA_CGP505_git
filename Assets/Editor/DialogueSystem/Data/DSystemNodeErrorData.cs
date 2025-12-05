using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DS.Data.Error
{
    using Elements;
    public class DSystemNodeErrorData
    {
        
        public DSystemErrorData ErrorData {get; set;}
        public List<DSystemNode> Nodes {get; set;}

        public DSystemNodeErrorData()
        {
            ErrorData = new DSystemErrorData();
            Nodes = new List<DSystemNode>();
        }

    }
}
