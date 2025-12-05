using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using System;

namespace DS.Elements
{
    public class DSystemGroup : Group
    {
        public string ID {get; set;}
        private Color baseBorderColour;
        private float baseBorderWitdth;
        public string OldTitle {get; set;}

        public DSystemGroup(string groupTitle, Vector2 pos)
        {
            ID = Guid.NewGuid().ToString();
            title = groupTitle;
            OldTitle = groupTitle;
            SetPosition(new Rect(pos, Vector2.zero));
            baseBorderColour = contentContainer.style.borderBottomColor.value;
            baseBorderWitdth = contentContainer.style.borderBottomWidth.value;
        }
        public void SetErrorCol(Color colour)
        {
            contentContainer.style.borderBottomColor = colour;
            contentContainer.style.borderBottomWidth = 5f;
            contentContainer.style.borderTopColor = colour;
            contentContainer.style.borderTopWidth = 5f;
        }
        public void ResetCol()
        {
            contentContainer.style.borderBottomColor = baseBorderColour;
            contentContainer.style.borderBottomWidth = baseBorderWitdth;
            contentContainer.style.borderTopColor = baseBorderColour;
            contentContainer.style.borderTopWidth = baseBorderWitdth;
        }

    }
}
