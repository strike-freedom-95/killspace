using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuControls : MonoBehaviour
{
    bool isLaunched = false;
    CanvasGroup mainCG;
    Animator animator;

    [SerializeField] GameObject NarrativeUI;
    [SerializeField] NarrativesObject narrative;

    void Awake()
    {
        mainCG = GetComponent<CanvasGroup>();
        animator = GetComponent<Animator>();
        Cursor.visible = false;
    }

    void Start()
    {
        if (FindObjectOfType<MusicScript>() != null)
            FindObjectOfType<MusicScript>().PlayMusic();

        TransitionScript.instance.PlayFadeInEffect();
        var narObj = Instantiate(NarrativeUI, Vector2.zero, Quaternion.identity);
        narObj.GetComponent<DialogueScript>().SetNarrative(narrative);
        StartCoroutine(CheckForNarrativeUI());
    }

    public void OnLaunchButtonPressed()
    {
        if (!isLaunched)
        {
            isLaunched = true;
            FindObjectOfType<PropShipMovement>().LaunchShip();
            FindObjectOfType<SceneHandler>().StartGame();
            mainCG.blocksRaycasts = false;
            DataHandlerScript.instance.isFirstLaunch = false;

            if (DataHandlerScript.instance.isGameStopped)
            DataHandlerScript.instance.isGameStopped = false;
        }
    }

    IEnumerator CheckForNarrativeUI()
{
    // Wait until the DialogueScript object is gone
    yield return new WaitUntil(() => GameObject.FindObjectOfType<DialogueScript>() == null);

    // Continue execution after DialogueScript is destroyed
    Debug.Log("DialogueScript object destroyed. Proceeding...");
    ShowMenuItems();
}

    public void ShowMenuItems()
    {
        animator.SetTrigger("isVisible");
    }
}
