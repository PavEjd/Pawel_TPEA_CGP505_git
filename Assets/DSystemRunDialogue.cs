using TMPro;
using UnityEngine;

namespace DS.Read
{
    //using Data.Save;
    using ScriptableObjects;
    public class DSystemRunDialogue
    {
        [SerializeField] private DSystemDialogueObj startingDialogue;
        [SerializeField] private TextMeshProUGUI textUI;
        
        private DSystemDialogueObj currentDialogue;
        private void Awake()
        {
            Debug.Log(startingDialogue.name);
            currentDialogue = startingDialogue;
            DisplayText();
        }
        private void DisplayText()
        {
            textUI.text = currentDialogue.Text;
            //OnOptionChosen(1);
        }
        private void OnOptionChosen(int choiceIndex)
        {
            DSystemDialogueObj nextDialogue = currentDialogue.Choices[choiceIndex].NextDialogue;
            //Debug.Log(currentDialogue.Choices);
            if (nextDialogue == null)
            {
                return;
            }
            currentDialogue = nextDialogue;
            DisplayText();
        }
    }
}
