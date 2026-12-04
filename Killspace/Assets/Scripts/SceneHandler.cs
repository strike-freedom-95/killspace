using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneHandler : MonoBehaviour
{
    // [SerializeField] GameObject transistion;

    const string TRANSITION_BOOL = "isSceneExit";
    const string TRANSITION_TAG = "Transistion";

    public static SceneHandler instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetGame()
    {
        StartCoroutine(ChangeSceneAfterDelay(SceneManager.GetActiveScene().buildIndex, 1));
    }

    public void QuitToMenu()
    {
        StartCoroutine(ChangeSceneAfterDelay(0, 1));
    }

    IEnumerator ChangeSceneAfterDelay(int buildIndex, float delay)
    {
        CreateTransition(true, 1.5f);
        yield return new WaitForSeconds(delay + 2);
        SceneManager.LoadScene(buildIndex);
    }

    public void CreateTransition(bool state, float delay = 0)
    {
        StartCoroutine(TransistionStartDelay(state, delay));
    }

    IEnumerator TransistionStartDelay(bool state, float delay)
    {
        // yield return new WaitForSeconds(delay);
        // var newTran = Instantiate(transistion, Vector2.zero, Quaternion.identity);
        // newTran.GetComponent<Animator>().SetBool(TRANSITION_BOOL, state);
        //  newTran.GetComponent<Animator>().StopPlayback();
        // string currentState = state ? "fade_out" : "fade_in";
        // newTran.GetComponent<Animator>().Play(currentState, 0, 0);

        yield return new WaitForSeconds(delay);
        if (state)
        {
            TransitionScript.instance.PlayFadeOutEffect();
        }
        else
        {
            TransitionScript.instance.PlayFadeInEffect();
        }
    }

    public void OnStartButtonPressed()
    {
        StartGame();
    }

    public void StartGame()
    {
        // FindObjectOfType<MusicScript>().PlayMusic();
        StartCoroutine(ChangeSceneAfterDelay(1, 0.5f));
    }

    public int GetCurrentSceneIndex()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }
}
