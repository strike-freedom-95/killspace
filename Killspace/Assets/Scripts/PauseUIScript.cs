using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseUIScript : MonoBehaviour
{
    public void OnYesButtonPressed()
    {
        Time.timeScale = 1;
        GetComponent<CanvasGroup>().alpha = 0;
        Debug.LogError("YES BUTTON PRESSED");
        GameControls gc = FindObjectOfType<GameControls>();
        gc.StopGame();
    }

    public void OnNoButtonPressed()
    {
        Time.timeScale = 1;
        Debug.LogError("NO BUTTON PRESSED");
        GetComponent<CanvasGroup>().alpha = 0;
        // Time.timeScale = 1;
    }
}
