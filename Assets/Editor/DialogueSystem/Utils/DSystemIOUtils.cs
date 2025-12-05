using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.Linq;
using UnityEditor.Experimental.GraphView;
//Mine
namespace DS.Utils
{
    using Data;
    using Data.Save;
    using ScriptableObjects;
    using Windows;
    using Elements;


    public static class DSystemIOUtils
    {
        private static DSystemGraphView graphView;
        private static string graphFileName;
        private static string containerFolderP;
        private static List<DSystemGroup> groups;
        private static List<DSystemNode> nodes;
        private static Dictionary<string, DSystemDialogueGroupObj> createdDialogueGroups;
        private static Dictionary<string, DSystemDialogueObj> createdDialogues;
        private static Dictionary<string, DSystemGroup> loadedGroups;
        private static Dictionary<string, DSystemNode> loadedNodes;
        public static void Initialize(DSystemGraphView dsGraphView, string graphN)
        {
            graphView = dsGraphView;
            graphFileName = graphN;
            containerFolderP = $"Assets/DialogueSystem/Dialogues/{graphFileName}";
            groups = new List<DSystemGroup>();
            nodes = new List<DSystemNode>();
            createdDialogueGroups = new Dictionary<string, DSystemDialogueGroupObj>();
            createdDialogues = new Dictionary<string, DSystemDialogueObj>();
            loadedGroups = new Dictionary<string, DSystemGroup>();
            loadedNodes = new Dictionary<string, DSystemNode>();
        }
        //Saving
        public static void Save()
        {
            CreateBaseFolders();
            GetEleFromGraphView();

            DSystemGraphSaveDataObj graphData = CreateAsset<DSystemGraphSaveDataObj>("Assets/Editor/DialogueSystem/Graphs", $"{graphFileName}Graph");
            graphData.Initialize(graphFileName);
            DSystemContainerObj DiaContainer = CreateAsset<DSystemContainerObj>(containerFolderP, graphFileName);
            DiaContainer.Initialize(graphFileName);
            SaveGroups(graphData, DiaContainer);
            SaveNodes(graphData, DiaContainer);

            SaveAsset(graphData);
            SaveAsset(DiaContainer);
        }

        private static void SaveGroups(DSystemGraphSaveDataObj graphData, DSystemContainerObj diaContainer)
        {
            List<string> groupNames = new List<string>();
            foreach (DSystemGroup group in groups)
            {
                SaveGroupToGraph(group, graphData);
                SaveGroupToScrObj(group, diaContainer);
                groupNames.Add(group.title);
            }
            UpdateOldGroups(groupNames, graphData);
        }
        private static void SaveNodes(DSystemGraphSaveDataObj graphData, DSystemContainerObj diaContainer)
        {
            SerializableDictionary<string, List<string>> groupNodeNames = new SerializableDictionary<string, List<string>>();
            List<string> ungroupedNodeName = new List<string>();
            foreach (DSystemNode node in nodes)
            {
                SaveNodeToGraph(node, graphData);
                SaveNodeToScrObj(node, diaContainer);
                if (node.Group != null)
                {
                    groupNodeNames.AddItem(node.Group.title, node.DialogueName);
                    continue;
                }
                ungroupedNodeName.Add(node.DialogueName);
            }
            UpdateDialChoiConnect();
            UpdateOldGroupedNodes(groupNodeNames, graphData);
            UpdateOldUngroupedNodes(ungroupedNodeName, graphData);
        }

        private static void SaveNodeToGraph(DSystemNode node, DSystemGraphSaveDataObj graphData)
        {
            List<DSystemChoiceSaveData> choices = CopyNodeChoices(node.Choices);

            DSystemNodeSaveData nodeData = new DSystemNodeSaveData()
            {
                ID = node.ID,
                Name = node.DialogueName,
                Choices = node.Choices,
                Text = node.Text,
                GroupID = node.Group?.ID,
                DialogueType = node.DialogueType,
                Position = node.GetPosition().position
            };
            graphData.Nodes.Add(nodeData);
        }

        private static void SaveGroupToGraph(DSystemGroup group, DSystemGraphSaveDataObj graphData)
        {
            DSystemGroupSaveData groupData = new DSystemGroupSaveData()
            {
                ID = group.ID,
                Name = group.title,
                Position = group.GetPosition().position
            };
            graphData.Groups.Add(groupData);
        }
        private static void SaveNodeToScrObj(DSystemNode node, DSystemContainerObj diaContainer)
        {
            DSystemDialogueObj dialogue;
            if (node.Group != null)
            {
                dialogue = CreateAsset<DSystemDialogueObj>($"{containerFolderP}/Groups/{node.Group.title}/Dialogues", node.DialogueName);
                diaContainer.DialogueGroups.AddItem(createdDialogueGroups[node.Group.ID], dialogue);
            }
            else
            {
                dialogue = CreateAsset<DSystemDialogueObj>($"{containerFolderP}/Global/Dialogues", node.DialogueName);
                diaContainer.UngroupedDialogues.Add(dialogue);
            }
            dialogue.Initialize(node.DialogueName, node.Text, ConvNodeChoToDialCho(node.Choices), node.DialogueType, node.IsStartNode());
            createdDialogues.Add(node.ID, dialogue);
            SaveAsset(dialogue);
        }
        private static void SaveGroupToScrObj(DSystemGroup group, DSystemContainerObj diaContainer)
        {
            string groupName = group.title;
            CreateFolder($"{containerFolderP}/Groups", groupName);
            CreateFolder($"{containerFolderP}/Groups/{groupName}", "Dialogues");

            DSystemDialogueGroupObj dialogueGroup = CreateAsset<DSystemDialogueGroupObj>($"{containerFolderP}/Groups/{groupName}", groupName);
            dialogueGroup.Initialize(groupName);
            createdDialogueGroups.Add(group.ID, dialogueGroup);

            diaContainer.DialogueGroups.Add(dialogueGroup, new List<DSystemDialogueObj>());
            SaveAsset(dialogueGroup);
        }

        private static void UpdateOldGroups(List<string> currGroupNs, DSystemGraphSaveDataObj graphData)
        {
            if (graphData.OldGroupNames != null && graphData.OldGroupNames.Count != 0)
            {
                List<string> groupsToDel = graphData.OldGroupNames.Except(currGroupNs).ToList();
                foreach (string groupToDel in groupsToDel)
                {
                    RemoveFolder($"{containerFolderP}/Groups/{groupToDel}");
                }
            }
            graphData.OldGroupNames = new List<string>(currGroupNs);
        }
        private static void UpdateOldGroupedNodes(SerializableDictionary<string, List<string>> curGroupNodeNs, DSystemGraphSaveDataObj graphData)
        {
            if (graphData.OldGroupNodeNames != null && graphData.OldGroupNodeNames.Count != 0)
            {
                foreach (KeyValuePair<string, List<string>> oldGroupedNode in graphData.OldGroupNodeNames)
                {
                    List<string> nodesForRemoval = new List<string>();
                    if (curGroupNodeNs.ContainsKey(oldGroupedNode.Key))
                    {
                        nodesForRemoval = oldGroupedNode.Value.Except(curGroupNodeNs[oldGroupedNode.Key]).ToList();
                    }
                    foreach (string nodeForRemoval in nodesForRemoval)
                    {
                        RemoveAsset($"{containerFolderP}/Groups/{oldGroupedNode}/Dialogues", nodeForRemoval);
                    }
                }
            }
            graphData.OldGroupNodeNames = new SerializableDictionary<string, List<string>>(curGroupNodeNs);
        }
        private static void UpdateOldUngroupedNodes(List<string> curUngroupNodeN, DSystemGraphSaveDataObj graphData)
        {
            if (graphData.OldUngroupedNames != null && graphData.OldUngroupedNames.Count != 0) //NodeNames
            {
                List<string> nodesForRemoval = graphData.OldUngroupedNames.Except(curUngroupNodeN).ToList();
                foreach (string nodeForRemoval in nodesForRemoval)
                {
                    RemoveAsset($"{containerFolderP}/Global/Dialogues", nodeForRemoval);
                }

            }
            graphData.OldUngroupedNames = new List<string>(curUngroupNodeN);
        }

        private static List<DSystemDialogueChoiceData> ConvNodeChoToDialCho(List<DSystemChoiceSaveData> nodeChoices)
        {
            List<DSystemDialogueChoiceData> dialogueChoices = new List<DSystemDialogueChoiceData>();
            foreach (DSystemChoiceSaveData nodeChoice in nodeChoices)
            {
                DSystemDialogueChoiceData choiceData = new DSystemDialogueChoiceData()
                {
                    Text = nodeChoice.Text
                };
                dialogueChoices.Add(choiceData);
            }
            return dialogueChoices;
        }
        private static void UpdateDialChoiConnect()
        {
            foreach (DSystemNode node in nodes)
            {
                DSystemDialogueObj dialogue = createdDialogues[node.ID];
                for (int choiceIndex = 0; choiceIndex < node.Choices.Count; ++choiceIndex)
                {
                    DSystemChoiceSaveData nodeChoice = node.Choices[choiceIndex];
                    if (string.IsNullOrEmpty(nodeChoice.NodeID))
                    {
                        //Debug.Log("Here");
                        continue;
                    }
                    dialogue.Choices[choiceIndex].NextDialogue = createdDialogues[nodeChoice.NodeID];
                   // Debug.Log(dialogue.Choices.Count+"a");
                    SaveAsset(dialogue);
                }
            }
        }


        private static void GetEleFromGraphView()
        {
            Type gType = typeof(DSystemGroup);
            graphView.graphElements.ForEach(graphEle =>
            {
                if (graphEle is DSystemNode node)
                {
                    nodes.Add(node);
                    return;
                }
                if (graphEle.GetType() == gType)
                {
                    DSystemGroup group = (DSystemGroup)graphEle;
                    groups.Add(group);
                    return;
                }
            });

        }
        //Loading
        public static void Load()
        {
            DSystemGraphSaveDataObj graphData = LoadAsset<DSystemGraphSaveDataObj>("Assets/Editor/DialogueSystem/Graphs", graphFileName);
            if (graphData == null)
            {
                EditorUtility.DisplayDialog("File Loading Failed", "The file at this path could not be found:\n\n"
                + $"Assets/Editor/DialoguesSystem/Graphs/{graphFileName}\n\n"
                + "Ensure correct file is selected and it is placed in the correct folder path (see above)",
                "Okay");
                return;
            }
            DialogueEditorWindow.UpdateFileName(graphData.FileName);
            LoadGroups(graphData.Groups);
            LoadNodes(graphData.Nodes);
            LoadConnects();
        }
        private static void LoadGroups(List<DSystemGroupSaveData> groups)
        {
            foreach (DSystemGroupSaveData groupData in groups)
            {
                DSystemGroup group = graphView.CreateGroup(groupData.Name, groupData.Position);
                group.ID = groupData.ID;
                loadedGroups.Add(group.ID, group);
            }
        }
        private static void LoadNodes(List<DSystemNodeSaveData> nodes)
        {
            foreach (DSystemNodeSaveData nodeData in nodes)
            {
                List<DSystemChoiceSaveData> choices = CopyNodeChoices(nodeData.Choices);
                DSystemNode node = graphView.CreateNode(nodeData.Name, nodeData.DialogueType, nodeData.Position, false);
                node.ID = nodeData.ID;
                node.Choices = choices;
                node.Text = nodeData.Text;

                node.Draw();
                graphView.AddElement(node);
                loadedNodes.Add(node.ID, node);
                if (string.IsNullOrEmpty(nodeData.GroupID))
                {
                    continue;
                }
                DSystemGroup group = loadedGroups[nodeData.GroupID];
                node.Group = group;
                group.AddElement(node);
            }
        }
        private static void LoadConnects()
        {
            foreach (KeyValuePair<string, DSystemNode> loadedNode in loadedNodes)
            {
                foreach (Port choicePort in loadedNode.Value.outputContainer.Children())
                {
                    DSystemChoiceSaveData choiceData = (DSystemChoiceSaveData)choicePort.userData;
                    if (string.IsNullOrWhiteSpace(choiceData.NodeID))
                    { continue; }
                    DSystemNode nextNode = loadedNodes[choiceData.NodeID];
                    Port nextNodeInPort = (Port)nextNode.inputContainer.Children().First();
                    Edge edge = choicePort.ConnectTo(nextNodeInPort);
                    graphView.AddElement(edge);
                    loadedNode.Value.RefreshPorts();
                }
            }
        }

        private static void CreateBaseFolders()
        {
            CreateFolder("Assets/Editor/DialogueSystem", "Graphs");
            CreateFolder("Assets", "DialogueSystem");
            CreateFolder("Assets/DialogueSystem", "Dialogues");
            CreateFolder("Assets/DialogueSystem/Dialogues", graphFileName);
            CreateFolder(containerFolderP, "Global");
            CreateFolder(containerFolderP, "Groups");
            CreateFolder($"{containerFolderP}/Global", "Dialogues");
        }
        private static void CreateFolder(string path, string folderN)
        {
            if (AssetDatabase.IsValidFolder($"{path}/{folderN}"))
            {
                return;
            }
            AssetDatabase.CreateFolder(path, folderN);
        }
        private static void RemoveFolder(string fullPath)
        {
            FileUtil.DeleteFileOrDirectory($"{fullPath}.meta");
            FileUtil.DeleteFileOrDirectory($"{fullPath}/");
        }
        private static List<DSystemChoiceSaveData> CopyNodeChoices(List<DSystemChoiceSaveData> nodeChoices)
        {
            List<DSystemChoiceSaveData> choices = new List<DSystemChoiceSaveData>();
            foreach (DSystemChoiceSaveData choice in nodeChoices)
            {
                DSystemChoiceSaveData choiceData = new DSystemChoiceSaveData()
                {
                    Text = choice.Text,
                    NodeID = choice.NodeID
                };
                choices.Add(choiceData);
            }
            return choices;
        }
        private static Ty CreateAsset<Ty>(string path, string assetN) where Ty : ScriptableObject
        {
            string fullPath = $"{path}/{assetN}.asset";
            Ty asset = LoadAsset<Ty>(path, assetN);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<Ty>();
                AssetDatabase.CreateAsset(asset, fullPath);
            }
            return asset;
        }
        private static Ty LoadAsset<Ty>(string path, string assetN) where Ty : ScriptableObject
        {
            string fullPath = $"{path}/{assetN}.asset";
            return AssetDatabase.LoadAssetAtPath<Ty>(fullPath); ;
        }
        private static void RemoveAsset(string path, string assetN)
        {
            AssetDatabase.DeleteAsset($"{path}/{assetN}.asset");
        }
        private static void SaveAsset(UnityEngine.Object asset)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

    }
}