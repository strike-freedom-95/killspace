using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TurretScript : MonoBehaviour
{
    [SerializeField] Transform turretTransform;
    [SerializeField] float minTime, maxTime;
    [SerializeField] float minSpeed, maxSpeed;
    [SerializeField] ParticleSystem[] turrets;

    float speed = 1f;
    int direction = 1;
    bool isShipActive = true;

    void Start()
    {
        StartCoroutine(Randomizer());
        StartCoroutine(DisableTurrets());
    }

    void Update()
    {
        turretTransform.Rotate(Vector3.back * speed * direction *Time.deltaTime);
    }

    IEnumerator Randomizer()
    {
        while (true)
        {            
            speed = Random.Range(minSpeed, maxSpeed);
            direction = (Random.value > 0.5f) ? 1 : -1; 
            StartCoroutine(FireTurrets());

            yield return new WaitForSeconds(Random.Range(minTime, maxTime));

            if (!isShipActive)
            {
                yield break;
            }
        }
    }

    IEnumerator FireTurrets()
    {
        int shotCount = Random.Range(2, 20); 

        if(Random.value < 0.4f)
        shotCount = 0;

        while(shotCount > 0)
        {
            yield return null;
            foreach(var tu in turrets)
            {
                tu.Emit(1);
                yield return new WaitForSeconds(0.03f);
            }
            shotCount--;
        }
    }

    IEnumerator DisableTurrets()
    {
        yield return new WaitForSeconds(4);
        isShipActive = false;
    }
}
