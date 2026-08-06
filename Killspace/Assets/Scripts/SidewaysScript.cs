using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SidewaysScript : MonoBehaviour
{
    public Vector2 areaCenter;
    public Vector2 areaSize;
    public float forceStrength = 5f;
    public float stopDistance = 3;

    Rigidbody2D rb;
    Vector2 target;

    int dirVariation = 1;

    bool isShipReady = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // PickTarget();
        dirVariation = (Random.value > 0.5f) ? 1 : -1;
    }

    private void Update()
    {
        if (!isShipReady && transform.position.y < stopDistance)
        {
            isShipReady = true;
        }
    }

    void FixedUpdate()
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (!isShipReady)
        {
            rb.AddForce(Vector2.down * forceStrength);
            return;
        }

        EnterScreenSpace();

        /*Vector2 direction = (target - rb.position).normalized;
        rb.AddForce(direction * forceStrength);

        if (Vector2.Distance(rb.position, target) < 0.5f)
            PickTarget();*/
    }

    void PickTarget()
    {
        if (transform.position.y > stopDistance) return;

        if(transform.position.y < stopDistance)
        {
            target = new Vector2(
            Random.Range(areaCenter.x - areaSize.x / 2, areaCenter.x + areaSize.x / 2),
            stopDistance);
        }
        else
        {
            target = new Vector2(
            Random.Range(areaCenter.x - areaSize.x / 2, areaCenter.x + areaSize.x / 2),
            Random.Range(areaCenter.y - areaSize.y / 2, areaCenter.y + areaSize.y / 2));
        }        
    }

    void EnterScreenSpace()
    {
        if(transform.position.y > stopDistance)
        {
            rb.AddForce(Vector2.down * forceStrength);
        }
        else
        {
            rb.AddForce(Vector2.left * Mathf.Sin(Time.time) * forceStrength * dirVariation);
        }
    }
}
