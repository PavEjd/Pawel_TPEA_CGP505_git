using System.Collections;
using System.Collections.Generic;
//using PlasticGui.WorkspaceWindow;
using UnityEngine;

namespace DS.Data.Error
{
    public class DSystemErrorData
    {
        public Color Colour {get; set;}
        public DSystemErrorData()
        {
            ColourGen();
        }
        private void ColourGen()
        {
            Colour = new Color32
            (
                // 255,0,0,255 rgb
                (byte)Random.Range(200, 256),
                (byte)Random.Range(60, 125),
                (byte)Random.Range(60, 125),
                255
            );
        }

    }
}

