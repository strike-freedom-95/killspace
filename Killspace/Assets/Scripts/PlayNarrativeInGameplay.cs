using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayNarrativeInGameplay : MonoBehaviour
{
    [SerializeField] GameObject narrativeUI;
    [SerializeField] NarrativesObject endDialogues;

    public void CreateAndPlayNarrative()
    {
        GameObject narr = Instantiate(narrativeUI, Vector3.zero, Quaternion.identity);
        Debug.LogError("NARR CREATED : " + (narr == null));
        DialogueScript dialogue = narr.GetComponent<DialogueScript>();
        if (dialogue != null)
        {
            dialogue.SetNarrative(endDialogues);
        }
        else
        {
            Debug.LogWarning("DialogueScript component missing on narrativeUI prefab!");
        }
    }

}
