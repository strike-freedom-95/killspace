using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] ParticleSystem[] arsenal;
    [SerializeField] float firingDelay = 1f;
    [SerializeField] GameObject explosion;

    [SerializeField] GameObject shipSprite;
    [SerializeField] GameObject shipCollider;
    [SerializeField] ParticleSystem[] thrusters;
    [SerializeField] GameObject[] thrustType;
    [SerializeField] ParticleSystem hitParticles;
    [SerializeField] Color hitColor;
    [SerializeField] Sprite[] shipSprites;
    [SerializeField] SpriteRenderer shadowRenderer;
    [SerializeField] bool isSpaceMission = false;

    AudioSource gunSound;
    bool isFiring = false;
    bool isDead = false;

    CinemachineImpulseSource impulseSrc;
    SpriteRenderer sr;

    float health = 100;
    Color normalColor;
    int gunIndex = 0;
    private Vector3[] thrusterPos;

    IEnumerator damagerHandler;

    // STRING CONSTANTS
    const string ENEMY_TAG = "Enemy";

    private void Awake()
    {
        sr = shipSprite.GetComponent<SpriteRenderer>();
        normalColor = Color.white;
        damagerHandler = DamageEffect();
        TurnOnAfterBurner(true);
        StartCoroutine(DisableABAfterDelay(3));

        thrusterPos = new Vector3[thrusters.Length];

        for (int i = 0; i < thrusters.Length; i++)
        {
            thrusterPos[i] = thrusters[i].transform.localPosition;
        }
    }

    void TurnOnAfterBurner(bool status)
    {
        thrustType[0].SetActive(status);
        thrustType[1].SetActive(!status);
    }

    IEnumerator DisableABAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        TurnOnAfterBurner(false);
    }

    int LevelCheck()
    {
        if (DataHandlerScript.instance == null)
        {
            return 0;
        }

        int level = DataHandlerScript.instance.diffLevel;
        switch (level)
        {
            case 0: return 5;
            case 1: return 3;
            case 2: return 1;
            default: return 0;
        }
    }

    private void Start()
    {
        impulseSrc = GetComponent<CinemachineImpulseSource>();
        gunSound = GetComponent<AudioSource>();
        // Debug.LogError("TRIGGERERED");
        // FindObjectOfType<SceneHandler>().CreateTransition(false,3); // To trigger the transistion animation
        // TransitionScript.instance.PlayExitSceneEvent();
        TransitionScript.instance.PlayFadeInEffect();

        if (FindObjectOfType<MusicScript>() != null)
            FindObjectOfType<MusicScript>().PlayMusic();

        FindObjectOfType<GameManager>().ResetScore();

        health = LevelCheck();
        DataHandlerScript.instance.livesLeft = health;
        FindObjectOfType<GameManager>().UpdateLivesCount();

        shadowRenderer.gameObject.SetActive(!isSpaceMission);
    }

    public void SetPlayerSprite(int index)
    {
        sr.sprite = shipSprites[index];

        if (!isSpaceMission)
            shadowRenderer.sprite = shipSprites[index];

        float offset = index switch
        {
            < 0 => -0.025f,
            > 0 => 0.025f,
            _ => 0f
        };

        for (int i = 0; i < thrusters.Length; i++)
        {
            float direction = i % 2 == 0 ? 1f : -1f;

            thrusters[i].transform.localPosition =
                thrusterPos[i] + Vector3.right * (offset * direction);
        }

        /*if(index < 0)
        {
            thrusters[0].gameObject.transform.position = thrusterPos[0] + new Vector2(-0.025f, 0);
            thrusters[1].gameObject.transform.position = thrusterPos[1] + new Vector2(0.025f, 0);
            thrusters[2].gameObject.transform.position = thrusterPos[2] + new Vector2(-0.025f, 0);
            thrusters[3].gameObject.transform.position = thrusterPos[3] + new Vector2(0.025f, 0);
        }
        else if(index > 0)
        {
            thrusters[0].gameObject.transform.position = thrusterPos[0] + new Vector2(0.025f, 0);
            thrusters[1].gameObject.transform.position = thrusterPos[1] + new Vector2(-0.025f, 0);
            thrusters[2].gameObject.transform.position = thrusterPos[2] + new Vector2(0.025f, 0);
            thrusters[3].gameObject.transform.position = thrusterPos[3] + new Vector2(-0.025f, 0);
        }
        else
        {
            thrusters[0].gameObject.transform.position = thrusterPos[0];
            thrusters[1].gameObject.transform.position = thrusterPos[1];
            thrusters[2].gameObject.transform.position = thrusterPos[2];
            thrusters[3].gameObject.transform.position = thrusterPos[3];
        }*/
    }

    public void FireGun()
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (isDead)
            return;

        if (isFiring)
            return;

        switch (gunIndex)
        {
            case 0: SingleGunFire(); break;
            case 1: DualGunFire(); break;
            case 2: TriGunFire(); break;
            case 3: QuadGunFire(); break;
            case 4: AllGunsFire(); break;
            default: break;
        }

        // QuadGunFire();
        // TriGunFire();
        // DualGunFire();
        // SingleGunFire();
        // AllGunsFire();
    }

    IEnumerator ReloadDelay()
    {
        yield return new WaitForSeconds(firingDelay);
        isFiring = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (collision.gameObject.CompareTag(ENEMY_TAG) && !isDead)
        {
            DeathSequence();
            // health -= Random.Range(40, 70);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Crate"))
        {
            int choice = (int)Random.Range(0, 2);

            switch (choice)
            {
                case 0: IncreaseHealth(); break;
                case 1: IncreaseArsenal(); break;
                default: break;
            }

            Destroy(collision.gameObject);
        }
    }

    private void DeathSequence()
    {
        StopCoroutine(damagerHandler);
        // FindObjectOfType<SceneHandler>().CreateTransition(true); // To trigger the transistion animation

        isDead = true;
        // FindObjectOfType<SceneHandler>().ResetGame();
        GetComponentInChildren<CircleCollider2D>().enabled = false;
        Instantiate(explosion, transform.position, Quaternion.identity);

        shipSprite.SetActive(false);
        shipCollider.SetActive(false);
        // thruster.Stop();

        foreach (var engine in thrusters)
        {
            engine.Stop();
        }

        // FindObjectOfType<GameManager>().ResetScore();
        FindObjectOfType<GameControls>().StopGame();

        if (!DataHandlerScript.instance.isGameStopped)
            DataHandlerScript.instance.isGameStopped = true;

        // Destroy(gameObject, 3);
    }

    private void OnParticleCollision(GameObject other)
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (other.CompareTag(ENEMY_TAG))
        {

            health -= Random.Range(10, 40);

            StartCoroutine(DamageEffect());

            if (health < 0)
                DeathSequence();
        }
    }

    public bool IsPlayerDead()
    {
        return isDead;
    }

    IEnumerator DamageEffect()
    {
        if (isDead)
            yield break;

        DataHandlerScript.instance.livesLeft = health;
        FindObjectOfType<GameManager>().UpdateLivesCount();

        if (Application.isMobilePlatform)
        {
#if UNITY_ANDROID
            Handheld.Vibrate();
#endif
        }

        Instantiate(hitParticles, transform.position, Quaternion.identity);
        shipSprite.GetComponent<SpriteRenderer>().color = hitColor;
        yield return new WaitForSeconds(0.05f);
        shipSprite.GetComponent<SpriteRenderer>().color = normalColor;
        FindObjectOfType<ScoreKeeper>().PlayDamageEffect();
        impulseSrc.GenerateImpulse();
    }

    void IncreaseHealth()
    {
        health = Mathf.Clamp(health + 25, 0, 100);
        DataHandlerScript.instance.livesLeft = health;
        FindObjectOfType<GameManager>().UpdateLivesCount();
        FindObjectOfType<ScoreKeeper>().DisplayVoiceText("+1 Extra Life!!");
    }

    void IncreaseArsenal()
    {
        FindObjectOfType<ScoreKeeper>().DisplayVoiceText("Gun Upgrade!!");
        gunIndex = (int)Mathf.Clamp(gunIndex + 1, 0, arsenal.Length - 1);
    }

    void SingleGunFire()
    {
        if (!arsenal[0].isEmitting && !isFiring)
        {
            arsenal[0].Emit(1);
            gunSound.Play();
        }
        isFiring = true;
        GetComponent<Animator>().Play("player_firing", 0, 0);
        StartCoroutine(ReloadDelay());
    }

    void DualGunFire()
    {
        if (!arsenal[1].isEmitting && !isFiring)
        {
            arsenal[1].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[3].isEmitting && !isFiring)
        {
            arsenal[3].Emit(1);
            gunSound.Play();
        }
        isFiring = true;
        StartCoroutine(ReloadDelay());
    }

    void TriGunFire()
    {
        if (!arsenal[0].isEmitting && !isFiring)
        {
            arsenal[0].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[1].isEmitting && !isFiring)
        {
            arsenal[1].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[3].isEmitting && !isFiring)
        {
            arsenal[3].Emit(1);
            gunSound.Play();
        }
        isFiring = true;
        StartCoroutine(ReloadDelay());
    }

    void QuadGunFire()
    {
        if (!arsenal[1].isEmitting && !isFiring)
        {
            arsenal[1].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[3].isEmitting && !isFiring)
        {
            arsenal[3].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[2].isEmitting && !isFiring)
        {
            arsenal[2].Emit(1);
            gunSound.Play();
        }
        if (!arsenal[4].isEmitting && !isFiring)
        {
            arsenal[4].Emit(1);
            gunSound.Play();
        }
        isFiring = true;
        StartCoroutine(ReloadDelay());
    }

    void AllGunsFire()
    {
        foreach (var gun in arsenal)
        {
            if (!gun.isEmitting && !isFiring)
            {
                gun.Emit(1);
                gunSound.Play();
            }
        }
        isFiring = true;
        StartCoroutine(ReloadDelay());
    }
}
