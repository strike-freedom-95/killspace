using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueTemplate
{
    public Image storyImage;
}

public class DialogueScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI narrativeText;

    [Header("Dialogues")]
    [SerializeField] float textSpeed = 0.05f;

    bool isPlaying = false;
    bool isFirstLaunch = true;
    int index = 0;
    Animator uiAnimator;
    public string[] narrativeScript;

    void Awake()
    {
        uiAnimator = GetComponent<Animator>();
    }

    void OnDestroy()
    {
        Debug.LogError("NARRATIVE UI DESTROYED");
    }

    void Start()
    {
        isFirstLaunch = DataHandlerScript.instance.isFirstLaunch;
        if (!isFirstLaunch && SceneHandler.instance.GetCurrentSceneIndex() == 0)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (!isFirstLaunch)
            return;

        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && !isPlaying && index < narrativeScript.Length)
        {
            StartCoroutine(WriteDialogue(narrativeScript[index], textSpeed));
            index++;
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            StartCoroutine(CloseNarrativeUI());
        }
    }

    IEnumerator WriteDialogue(string message, float speed)
    {
        isPlaying = true;
        StringBuilder output = new StringBuilder();

        for (int i = 0; i < message.Length; i++)
        {
            output.Append(message[i]);
            narrativeText.text = output.ToString();
            yield return new WaitForSeconds(speed);
        }

        isPlaying = false;

        if (index >= narrativeScript.Length)
        {
            Debug.Log("Dialogue finished!");
            StartCoroutine(CloseNarrativeUI());
            // Trigger end-of-dialogue event here
        }
    }

    IEnumerator CloseNarrativeUI()
    {
        // Wait before starting fade
        yield return new WaitForSeconds(1);
        uiAnimator.SetTrigger("isClosed");

        CanvasGroup cg = GetComponent<CanvasGroup>();
        float duration = 1f; // fade duration in seconds
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            yield return null;
        }

        // Ensure it's fully invisible and non-interactable
        cg.alpha = 0f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        // Optional pause before destroying
        yield return new WaitForSeconds(1);
        Destroy(gameObject);
    }

    public void SetNarrative(NarrativesObject narrative)
    {
        narrativeScript = narrative.narrativeTexts;
        StartCoroutine(WriteDialogue(narrativeScript[index], textSpeed));
        index++;
    }

}
