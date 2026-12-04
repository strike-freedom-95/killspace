using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WormholeScript : MonoBehaviour
{
    [SerializeField] bool isTest = false;
    [SerializeField] float moveSpeed = 1f;


    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (!isTest)
            StartCoroutine(MoveTowardsZero());
        else
            transform.position = Vector3.zero;
    }

    IEnumerator MoveTowardsZero()
    {
        Vector3 target = Vector3.zero;

        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }
    }

    public void WormholeDestruction()
    {
        Destroy(gameObject);
    }
}
