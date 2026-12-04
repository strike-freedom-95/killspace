using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinner : MonoBehaviour
{
    [SerializeField] Vector3 spinVector;
    [SerializeField] float speedMultiplier = 1;

    void Update()
    {
        transform.Rotate(spinVector * speedMultiplier * Time.deltaTime);
    }
}
