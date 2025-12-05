using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

namespace DS.Windows
{
    using Data.Error;
    using Data.Save;
    using Elements;
    using Enumerations;
    using Utils;
    public class DSystemGraphView : GraphView
    {
        private DialogueEditorWindow editorWindow;
        private SerializableDictionary<string, DSystemNodeErrorData> ungroupedNodes;
        private SerializableDictionary<string, DSystemGroupErrorData> groups;
        private SerializableDictionary<Group, SerializableDictionary<string, DSystemNodeErrorData>> groupedNodes;
        private int repeatedNamesN;
        public int RepatedNamesN
        {
            get { return repeatedNamesN; }
            set
            {
                repeatedNamesN = value;
                if (repeatedNamesN == 0)
                {
                    editorWindow.EnableSave();
                }
                if (repeatedNamesN == 1)
                {
                    editorWindow.DisableSave();
                }
            }
        }
        public DSystemGraphView(DialogueEditorWindow dialogueEditorWindow)
        {
            editorWindow = dialogueEditorWindow;
            ungroupedNodes = new SerializableDictionary<string, DSystemNodeErrorData>();
            groups = new SerializableDictionary<string, DSystemGroupErrorData>();
            groupedNodes = new SerializableDictionary<Group, SerializableDictionary<string, DSystemNodeErrorData>>();
            AddManipulators();

            AddGridBackground();
            OnElmDelete();
            AddedToGroup();
            RemovedFromGroup();
            GroupRenamed();
            GraphViewChange();
            AddStyles();//Keep as Last
        }
        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            List<Port> availablePorts = new List<Port>();
            ports.ForEach(port =>
            {
                if (startPort == port)
                {
                    return;
                }
                if (startPort.node == port.node)
                {
                    return;
                }
                if (startPort.direction == port.direction)
                {
                    return;
                }
                availablePorts.Add(port);
            });

            return availablePorts;
        }
        private void AddGridBackground()
        {
            GridBackground gridBackground = new GridBackground();
            gridBackground.StretchToParentSize();
            Insert(0, gridBackground);
        }

        private void AddStyles()
        {
            this.AddStyleSheets("DialogueSystem/DSystemGraphViewStyles.uss", "DialogueSystem/DSystemStyles.uss");
        }
        private void AddManipulators()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(CreateNodeContextualMenu("Add single choice node", DSystemDialogueType.SingleChoice));
            this.AddManipulator(CreateNodeContextualMenu("Add multi choice node", DSystemDialogueType.MultiChoice));
            this.AddManipulator(new ContentDragger());

            this.AddManipulator(CreateGroupContextMeny());


        }
        private IManipulator CreateGroupContextMeny()
        {
            ContextualMenuManipulator contextualMenuManipulator = new ContextualMenuManipulator
            (
                menuEvent => menuEvent.menu.AppendAction("Create Group", actionEvent => CreateGroup("Dialogue Group", actionEvent.eventInfo.localMousePosition))
            );
            return contextualMenuManipulator;
        }
        private IManipulator CreateNodeContextualMenu(string actionTitle, DSystemDialogueType dialogueType)
        {
            ContextualMenuManipulator contextualMenuManipulator = new ContextualMenuManipulator
            (
                menuEvent => menuEvent.menu.AppendAction(actionTitle, actionEvent => AddElement(CreateNode("Dialogue Name",dialogueType, actionEvent.eventInfo.localMousePosition)))
            );
            return contextualMenuManipulator;
        }
        public DSystemNode CreateNode(string nodeName, DSystemDialogueType dialogueType, Vector2 position, bool willDraw = true)
        {
            Type nodeType = Type.GetType($"DS.Elements.DSystem{dialogueType}Node");
            DSystemNode node = (DSystemNode)Activator.CreateInstance(nodeType);
            node.Initialize(nodeName, this, position);
            if (willDraw)
            {
                node.Draw();
            }

            AddUngroupedNode(node);

            return node;

        }
        public DSystemGroup CreateGroup(string title, Vector2 localMousePosition)
        {
            DSystemGroup group = new DSystemGroup(title, localMousePosition);
            AddGroup(group);
            AddElement(group);
            foreach (GraphElement selected in selection)
            {
                if (!(selected is DSystemNode))
                {
                    continue;
                }
                DSystemNode node = (DSystemNode)selected;
                group.AddElement(node);
            }
            return group;
        }

        private void AddGroup(DSystemGroup group)
        {
            string groupName = group.title;
            if (!groups.ContainsKey(groupName))
            {
                DSystemGroupErrorData groupErrorData = new DSystemGroupErrorData();
                groupErrorData.Groups.Add(group);
                groups.Add(groupName, groupErrorData);
                return;
            }
            groups[groupName].Groups.Add(group);
            Color errColour = groups[groupName].ErrorData.Colour;
            group.SetErrorCol(errColour);

            if (groups[groupName].Groups.Count == 2)
            {
                ++RepatedNamesN;
                groups[groupName].Groups[0].SetErrorCol(errColour);
            }
        }
        private void RemoveGroup(DSystemGroup group)
        {
            string oldGroupName = group.OldTitle;
            List<DSystemGroup> gL = groups[oldGroupName].Groups;
            gL.Remove(group);
            group.ResetCol();

            if (gL.Count == 1)
            {
                --RepatedNamesN;
                gL[0].ResetCol();
                return;
            }
            if (gL.Count == 0)
            {
                groups.Remove(gL);
            }

        }
        public void AddUngroupedNode(DSystemNode node)
        {
            string nodeName = node.DialogueName;
            if (!ungroupedNodes.ContainsKey(nodeName))
            {
                DSystemNodeErrorData nodeErrorData = new DSystemNodeErrorData();
                nodeErrorData.Nodes.Add(node);
                ungroupedNodes.Add(nodeName, nodeErrorData);
                return;
            }
            ungroupedNodes[nodeName].Nodes.Add(node);

            Color errorColour = ungroupedNodes[nodeName].ErrorData.Colour;
            node.SetErrorCol(errorColour);
            if (ungroupedNodes[nodeName].Nodes.Count == 2)
            {
                ++RepatedNamesN;
                ungroupedNodes[nodeName].Nodes[0].SetErrorCol(errorColour);
            }
        }
        public void RemoveUngroupNode(DSystemNode node)
        {
            string nodeName = node.DialogueName;
            ungroupedNodes[nodeName].Nodes.Remove(node);
            node.ResetCol();
            if (ungroupedNodes[nodeName].Nodes.Count == 1)
            {
                --RepatedNamesN;
                ungroupedNodes[nodeName].Nodes[0].ResetCol();
            }
            if (ungroupedNodes[nodeName].Nodes.Count == 0)
            {
                ungroupedNodes.Remove(nodeName);
            }
        }
        private void OnElmDelete()
        {
            deleteSelection = (operationName, AskUser) =>
            {
                Type groupType = typeof(DSystemGroup);
                Type edgeType = typeof(Edge);
                List<DSystemGroup> groupsToDelete = new List<DSystemGroup>();
                List<DSystemNode> toBeRemoved = new List<DSystemNode>();
                List<Edge> edgesDel = new List<Edge>();
                foreach (GraphElement element in selection)
                {
                    if (element is DSystemNode node)
                    {
                        toBeRemoved.Add(node);
                        continue;
                    }
                    if (element.GetType() == edgeType)
                    {
                        Edge edge = (Edge)element;
                        edgesDel.Add(edge);
                        continue;
                    }
                    if (element.GetType() != groupType)
                    {
                        continue;
                    }

                    DSystemGroup group = (DSystemGroup)element;
                    groupsToDelete.Add(group);
                }

                foreach (DSystemGroup group in groupsToDelete)
                {
                    List<DSystemNode> groupNodes = new List<DSystemNode>();
                    foreach (GraphElement groupElm in group.containedElements)
                    {
                        if (!(groupElm is DSystemNode))
                        {
                            continue;
                        }
                        groupNodes.Add((DSystemNode)groupElm);
                    }
                    group.RemoveElements(groupNodes);
                    RemoveGroup(group);
                    RemoveElement(group);//a
                }
                DeleteElements(edgesDel);
                foreach (DSystemNode node in toBeRemoved)
                {
                    if (node.Group != null)
                    {
                        node.Group.RemoveElement(node);
                    }
                    RemoveUngroupNode(node);
                    node.unplugAll();
                    RemoveElement(node);
                }
            };
        }


        private void AddedToGroup()
        {
            elementsAddedToGroup = (group, elements) =>
            {
                foreach (GraphElement element in elements)
                {
                    if (!(element is DSystemNode))
                    {
                        continue;
                    }
                    DSystemGroup nodeGroup = (DSystemGroup)group;
                    DSystemNode node = (DSystemNode)element;
                    RemoveUngroupNode(node);
                    AddGroupedNode(node, nodeGroup);//adding to group
                }
            };
        }
        private void RemovedFromGroup()
        {
            elementsRemovedFromGroup = (group, elements) =>
            {
                foreach (GraphElement element in elements)
                {
                    if (!(element is DSystemNode))
                    {
                        continue;
                    }
                    DSystemNode node = (DSystemNode)element;
                    RemoveGroupedNode(node, group);
                    AddUngroupedNode(node); //removal
                }
            };
        }

        public void RemoveGroupedNode(DSystemNode node, Group group)
        {
            string nodeName = node.DialogueName;
            groupedNodes[group][nodeName].Nodes.Remove(node);
            node.ResetCol();
            if (groupedNodes[group][nodeName].Nodes.Count == 1)
            {
                --RepatedNamesN;
                groupedNodes[group][nodeName].Nodes[0].ResetCol();
                return;
            }
            if (groupedNodes[group][nodeName].Nodes.Count == 0)
            {
                groupedNodes[group].Remove(nodeName);
                if (groupedNodes[group].Count == 0)
                {
                    groupedNodes.Remove(group);
                }
                ;
            }
            node.Group = null;

        }

        public void AddGroupedNode(DSystemNode node, DSystemGroup group)
        {
            string nodeName = node.DialogueName;
            node.Group = group;
            if (!groupedNodes.ContainsKey(group))
            {
                groupedNodes.Add(group, new SerializableDictionary<string, DSystemNodeErrorData>());
            }
            if (!groupedNodes[group].ContainsKey(nodeName))
            {
                DSystemNodeErrorData nodeErrorData = new DSystemNodeErrorData();
                nodeErrorData.Nodes.Add(node);
                groupedNodes[group].Add(nodeName, nodeErrorData);
                return;
            }
            groupedNodes[group][nodeName].Nodes.Add(node);
            Color errorColour = groupedNodes[group][nodeName].ErrorData.Colour;
            node.SetErrorCol(errorColour);

            if (groupedNodes[group][nodeName].Nodes.Count == 2)
            {
                ++RepatedNamesN;
                groupedNodes[group][nodeName].Nodes[0].SetErrorCol(errorColour);
            }
        }
        private void GroupRenamed()
        {
            groupTitleChanged = (group, newTitle) =>
            {
                DSystemGroup dsGroup = (DSystemGroup)group;
                dsGroup.title = newTitle.RemoveSpecialCharacters();
                if (string.IsNullOrEmpty(dsGroup.title))
                {
                    if (string.IsNullOrEmpty(dsGroup.OldTitle))
                    {
                        ++RepatedNamesN;
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(dsGroup.OldTitle))
                    {
                        --RepatedNamesN;
                    }
                }
                RemoveGroup(dsGroup);
                dsGroup.OldTitle = dsGroup.title;
                AddGroup(dsGroup);
            };
        }
        private void GraphViewChange()
        {
            graphViewChanged = (changes) =>
            {
                if (changes.edgesToCreate != null)
                {
                    foreach (Edge edge in changes.edgesToCreate)
                    {
                        DSystemNode nextNode = (DSystemNode)edge.input.node;
                        DSystemChoiceSaveData choiceData = (DSystemChoiceSaveData)edge.output.userData;
                        choiceData.NodeID = nextNode.ID;
                    }
                }
                if (changes.elementsToRemove != null)
                {
                    Type edgeType = typeof(Edge);
                    foreach (GraphElement ele in changes.elementsToRemove)
                    {
                        if (ele.GetType() != edgeType)
                        {
                            continue;
                        }
                        Edge edge = (Edge)ele;
                        DSystemChoiceSaveData choiceData = (DSystemChoiceSaveData)edge.output.userData;
                        choiceData.NodeID = "";
                    }
                }
                return changes;
            };
        }
        public void ClearGraph()
        {
            graphElements.ForEach(graphEle => RemoveElement(graphEle));
            groups.Clear();
            groupedNodes.Clear();
            ungroupedNodes.Clear();
            repeatedNamesN = 0;
            //Debug.Log(repeatedNamesN);
            /*Issue: when reseting graph that had an error, save button isn't re-enabled. 
            But if user adds an error then removes it, it does re-enable button.
            Will fix if i have time.*/
        }

    }


}
