using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class WormholeCollisionDetection : MonoBehaviour
{
    [Header("Particle FX")]
    [SerializeField] GameObject hitFX;
    [SerializeField] GameObject explosionFX;
    [SerializeField] GameObject massiveExplosion;

    [Header("Damage Parameters")]
    [SerializeField] int normalMinDamage = 1;
    [SerializeField] int normalMaxDamage = 10;
    [SerializeField] int critMinDamage = 50;
    [SerializeField] int critMaxDamage = 80;
    [SerializeField, Range(0f, 1f)] float critChance = 0.2f;

    [Header("Portal Status")]
    [SerializeField] int portalHealth = 500;

    List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    CinemachineImpulseSource cis;
    WormholeScript ws;
    bool isDead = false;

    void Start()
    {
        cis = GetComponentInParent<CinemachineImpulseSource>();
        ws = GetComponentInParent<WormholeScript>();
    }

    void OnParticleCollision(GameObject other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            {
                bool isCrit = Random.value < critChance;
                int damage = isCrit ? Random.Range(critMinDamage, critMaxDamage)
                                    : Random.Range(normalMinDamage, normalMaxDamage);

                portalHealth -= damage;
                portalHealth = Mathf.Max(portalHealth, 0);

                GameObject fxPrefab = isCrit ? explosionFX : hitFX;

                ParticleSystem ps = other.GetComponent<ParticleSystem>();
                int eventCount = ps.GetCollisionEvents(gameObject, collisionEvents);

                for (int i = 0; i < eventCount; i++)
                {
                    Vector3 contactPoint = collisionEvents[i].intersection;
                    Instantiate(fxPrefab, contactPoint, Quaternion.identity);

                    if (cis != null && isCrit)
                    {
                        cis.GenerateImpulse(0.25f);
                    }
                }

                if (portalHealth <= 0 && !isDead)
                {
                    isDead = true;
                    Debug.Log("Portal destroyed!");
                    // Add destruction logic here
                    if (ws != null)
                    {
                        cis.GenerateImpulse(0.5f);
                        Instantiate(massiveExplosion, transform.position, Quaternion.identity);
                        PlayNarrativeInGameplay pnig = FindObjectOfType<PlayNarrativeInGameplay>();
                        if(pnig != null)
                        {
                            Debug.LogError("[DONE] NARRATIVE PLAYER CREATED IN SCENE");
                            pnig.CreateAndPlayNarrative();
                        }
                        else
                        {
                            Debug.LogError("[ERROR] NARRATIVE PLAYER NOT FOUND IN SCENE");
                        }

                        ws.WormholeDestruction();
                    }
                }
            }
        }
    }
}
