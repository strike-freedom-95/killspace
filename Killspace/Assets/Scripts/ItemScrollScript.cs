using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemScrollScript : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;

    SpriteRenderer[] allSprites;

    void Start()
    {
        allSprites = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);

        int sortingOrder = Mathf.RoundToInt(-transform.position.y * 100);

        foreach (var sr in allSprites)
        {
            sr.sortingOrder = sortingOrder;
        }

        if (transform.position.y < -12f)
        {
            Destroy(gameObject);
        }
    }
}
