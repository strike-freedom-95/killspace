using System.Collections;
using UnityEngine;

public class PropShipMovement : MonoBehaviour
{
    bool isLaunched;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        isLaunched = false;
    }

    public void LaunchShip()
    {
        Debug.Log("<color=#00FF00>LAUNCH SEQUENCE INITIATED</color>");

        if (isLaunched)
            return;

        isLaunched = true;
        StartCoroutine(TakeOff());
    }

    IEnumerator TakeOff(float startDelay = 0)
    {
        yield return new WaitForSeconds(startDelay);
        animator.SetTrigger("isLaunched");
    }
}