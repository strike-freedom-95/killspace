using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StraightDown : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1;
    [SerializeField] float destroyDistance = 15;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(transform.position.y < -destroyDistance)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        rb.AddRelativeForce(Vector2.down * moveSpeed);
    }
}
