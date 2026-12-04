using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] treePrefabs;
    [SerializeField] float minTime, maxTime;
    [SerializeField] float minDistance = 2f;
    [SerializeField] Transform foliageParent;

    float lastTreeX;

    void Start()
    {
        lastTreeX = transform.position.x;
        StartCoroutine(SpawnTreesRandom());
    }

    IEnumerator SpawnTreesRandom()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));

            float newX;

            do
            {
                newX = transform.position.x + Random.Range(-8f, 8f);
            }
            while (Mathf.Abs(newX - lastTreeX) < minDistance);

            Instantiate(
                treePrefabs[Random.Range(0, treePrefabs.Length)],
                new Vector3(newX, transform.position.y, transform.position.z),
                Quaternion.identity,
                foliageParent
            );

            lastTreeX = newX;
        }
    }
}
