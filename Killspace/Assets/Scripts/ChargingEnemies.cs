using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChargingEnemies : MonoBehaviour
{
    [SerializeField] float minSpeed, maxSpeed;

    Rigidbody2D rb;
    float moveSpeed = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        moveSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void FixedUpdate()
    {
        rb.velocity = Vector2.down * moveSpeed;
    }
}
