using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitionScript : MonoBehaviour
{
    public static TransitionScript instance;
    Animator animator;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        animator = GetComponent<Animator>();
        PlayFadeInEffect();
    }

    public void PlayFadeInEffect()
    {
        animator.Play("fade_in", 0, 0);
    }

    public void PlayFadeOutEffect()
    {
        animator.Play("fade_out", 0, 0);
    }

    public void PlayExitSceneEvent()
    {
        animator.SetBool("isSceneExit", true);
    }
}
