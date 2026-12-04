using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.5f;

    private Material material;
    private float offset;

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
    }

    private void FixedUpdate()
    {
        offset += scrollSpeed * Time.fixedDeltaTime;

        material.mainTextureOffset = new Vector2(0f, offset);
    }
}