using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicEnemySpawner : MonoBehaviour
{
    /*[SerializeField] GameObject enemy;
    [SerializeField] float minTime, maxTime;

    private float lastSpawnX;

    private void Start()
    {
        StartCoroutine(SpawnEnemyAfterDelay());
    }    

    IEnumerator SpawnEnemyAfterDelay()
    {
        lastSpawnX = transform.position.x;

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTime, maxTime));

            float spawnX;

            do
            {
                spawnX = transform.position.x + Random.Range(-7f, 7f);
            }
            while (Mathf.Abs(spawnX - lastSpawnX) < 2f);

            Vector3 spawnPosition = new Vector3(
                spawnX,
                transform.position.y,
                transform.position.z
            );

            Instantiate(enemy, spawnPosition, Quaternion.identity);

            lastSpawnX = spawnX;
        }
    }*/

    [SerializeField] bool isTest = false;

    [SerializeField] float moveSpeed = 1f;

    void Start()
    {
        if(!isTest)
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


}
