using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DS.ScriptableObjects;

public class DialogueUI : MonoBehaviour
{
    [SerializeField] private DSystemDialogueObj startingDialogue;
    [SerializeField] private TextMeshProUGUI textUI;

    [SerializeField] private Transform choicesParent;      // Parent for choice buttons
    [SerializeField] private GameObject choiceButtonPrefab; // Prefab for choice buttons

    private DSystemDialogueObj currentDialogue;

    private void Awake()
    {
        currentDialogue = startingDialogue;
        ShowDialogueNode();
    }

    private void ShowDialogueNode()
    {
        // Set main dialogue text
        textUI.text = currentDialogue.Text;

        // Clear previous buttons
        foreach (Transform child in choicesParent)
            Destroy(child.gameObject);
        // Create a button for each choice
        for (int i = 0; i < currentDialogue.Choices.Count; i++)
        {
            int index = i; // Capture index for the button callback

            var choice = currentDialogue.Choices[i];

            GameObject buttonObj = Instantiate(choiceButtonPrefab, choicesParent);
            buttonObj.GetComponentInChildren<TextMeshProUGUI>().text = choice.Text;

            buttonObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                OnOptionChosen(index);
            });
        }
    }

    private void OnOptionChosen(int choiceIndex)
    {
        DSystemDialogueObj nextDialogue = currentDialogue.Choices[choiceIndex].NextDialogue;

        if (nextDialogue == null)
        {
            Debug.Log("Dialogue End");
            return;
        }

        currentDialogue = nextDialogue;
        ShowDialogueNode();
    }
}
