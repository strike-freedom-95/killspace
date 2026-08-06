using System.Collections;
using UnityEngine;

public enum EnemyType
{
    type01,
    type02,
    type03,
    type04,
    type05,
    type06,
    type07
}

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Firing")]
    [SerializeField] float firingChance = 0.7f;
    [SerializeField] float firingDelay = 0.1f;
    [SerializeField] ParticleSystem[] gun;

    [Header("Firing Sprites")]
    [SerializeField] Sprite[] firingSprites;
    [SerializeField] Sprite idleSprite;
    [SerializeField] SpriteRenderer shipRenderer;

    [Header("Safety Limits")]
    [SerializeField] float minimumFireInterval = 0.5f;  // never fire faster than this
    [SerializeField] int maxBurstRounds = 6;            // prevents insane bursts

    [SerializeField] EnemyType type;

    EnemyData eData;
    Coroutine firingSystem;

    bool isAnimating;

    void Awake()
    {
        eData = GetComponent<EnemyData>();
        firingSystem = StartCoroutine(RandomGunFire());
    }

    void Update()
    {
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

    IEnumerator RandomGunFire()
    {
        yield return new WaitForSeconds(Random.Range(1f, 3f));

        while (!eData.IsShipDestroyed())
        {
            float waitTime = GetClampedFireInterval();
            yield return new WaitForSeconds(waitTime);

            if (Random.value >= firingChance)
                continue;

            switch (type)
            {
                case EnemyType.type01:
                    yield return FireSingleRound();
                    break;

                case EnemyType.type02:
                    yield return FireBurst();
                    break;

                case EnemyType.type03:
                    yield return FireBurst();
                    break;

                default:
                    yield return FireSingleRound();
                    break;
            }
        }
    }

    float GetClampedFireInterval()
    {
        float difficultyAdjusted = 7f - DataHandlerScript.instance.diffLevel;

        // Guardrail: never allow zero/negative or absurdly small intervals
        difficultyAdjusted = Mathf.Clamp(
            difficultyAdjusted,
            minimumFireInterval,
            7f
        );

        return Random.Range(1f, difficultyAdjusted);
    }

    IEnumerator FireSingleRound()
    {
        foreach (var g in gun)
        {
            if (firingDelay > 0f)
                yield return new WaitForSeconds(firingDelay);

            g.Emit(1);
        }

        TriggerAnimation();
    }

    IEnumerator FireBurst()
    {
        int rounds = Random.Range(1, maxBurstRounds + 1);

        for (int i = 0; i < rounds; i++)
        {
            if (firingDelay > 0f)
                yield return new WaitForSeconds(firingDelay);

            foreach (var g in gun)
            {
                g.Emit(1);
            }

            TriggerAnimation();
        }
    }

    void TriggerAnimation()
    {
        if (!isAnimating)
            StartCoroutine(AnimateShipSprites(0.05f));
    }

    IEnumerator AnimateShipSprites(float playDelay)
    {
        if (firingSprites == null || firingSprites.Length == 0)
            yield break;

        isAnimating = true;

        foreach (var sprite in firingSprites)
        {
            shipRenderer.sprite = sprite;
            yield return new WaitForSeconds(playDelay);
        }

        yield return new WaitForSeconds(playDelay);
        shipRenderer.sprite = idleSprite;

        isAnimating = false;
    }

    public void StopGuns()
    {
        if (firingSystem != null)
        {
            StopCoroutine(firingSystem);
            firingSystem = null;
        }
    }

    void OnDisable()
    {
        StopGuns();
    }
}