using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameControls : MonoBehaviour
{
    GameObject player;
    float hMovement, vMovement;
    Rigidbody2D rb;
    bool isTriggerPressed = false;
    bool isGameQuit = false;
    bool isGameOver = false;
    bool isQuitActionStarted = false;
    bool isShipLocked = true;
    bool isPaused = false;

    [SerializeField] Joystick controlStick;
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] GameObject gameOverCanvas;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI quitMessage;
    [SerializeField] AudioClip gameQuitSFX;
    [SerializeField] float unlockTime = 5f;
    [SerializeField] CanvasGroup pauseCanvas;
 
    // STRING CONSTANT
    const string SHIP_TAG = "Human";
    const string HVALUE = "Horizontal";
    const string V_VALUE = "Vertical";
    const string FIRE_BUTTON = "Fire1";
    const string ANIM_GAMEOVER = "isGameOver";
    const string QUIT_TOUCH = "TOUCH SCREEN TO QUIT TO MAIN MENU";
    const string QUIT_BUTTON = "PRESS ANY KEY TO QUIT TO MAIN MENU";

    PlayerControls pc;


    private void Awake()
    {
        Cursor.visible = false;
        if (!Application.isMobilePlatform)
        {
            GetComponent<CanvasGroup>().alpha = 0;
        }

        pauseCanvas.alpha = 0;
    }

    private void Start()
    {
        // Debug.LogError("PLAYER COUNT : " + GameObject.FindGameObjectsWithTag("Human").Length); 
        gameOverCanvas.GetComponent<CanvasGroup>().alpha = 0;

        if (GameObject.FindGameObjectWithTag(SHIP_TAG) != null)
        {
            player = GameObject.FindGameObjectWithTag(SHIP_TAG);
            rb = player.GetComponent<Rigidbody2D>();
            pc = player.GetComponent<PlayerControls>();
        }

        StartCoroutine(UnlockShipAfterDelay(unlockTime));
    }

    IEnumerator UnlockShipAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isShipLocked = false;
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (Input.anyKey && !isQuitActionStarted)
            {
                isQuitActionStarted = true;
                QuitGameSequence();
            }
        }

        // AJ : If the game feels stuck check this area first
        if (DataHandlerScript.instance == null)
            return;

        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (player == null)
            return;

        if (Application.isMobilePlatform)
        {
            hMovement = controlStick.Horizontal;
            // Debug.LogError("HMOVEMETN : " + (hMovement));
            Shoot();
        }
        else
        {
            hMovement = Input.GetAxisRaw(HVALUE);
            vMovement = Input.GetAxisRaw(V_VALUE);
            PlayerSpriteHandler((int)hMovement);
            KMShoot();
            if (Input.GetKeyUp(KeyCode.Escape) && !isGameQuit)
            {
                // isGameQuit = true;
                // StopGame();
                Cursor.visible = false;
                isPaused = !isPaused;
                Time.timeScale = isPaused ? 0 : 1;
                pauseCanvas.alpha = isPaused ? 1 : 0;
                Cursor.visible = false;
            }
        }

    }

    void PlayerSpriteHandler(int hMovement)
    {
        if (isShipLocked)
            return;

        int index = 0;
        switch (hMovement)
        {
            case -1: index = 1; break;
            case 1: index = 2; break;
            case 0: index = 0; break;
        }
        pc.SetPlayerSprite(index);
    }

    private void KMShoot()
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (Input.GetButton(FIRE_BUTTON))
        {
            pc.FireGun();
        }
    }

    void Shoot()
    {
        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (isTriggerPressed)
        {
            if (player != null)
            {
                pc.FireGun();
            }
        }
    }

    private void FixedUpdate()
    {
        // AJ : If the game feels stuck check this area first
        if (DataHandlerScript.instance == null)
        {
            // Debug.LogError("Data Handler script is not in the scene");
            return;
        }

        if (DataHandlerScript.instance.isGameStopped)
            return;

        if (rb != null)
        {
            // rb.velocity = Vector2.right * hMovement * moveSpeed;

            // rb.AddForce(Vector2.right * hMovement * moveSpeed);
            if (isShipLocked)
                return;
            rb.AddForce(new Vector2(hMovement, vMovement) * moveSpeed);
        }
    }

    public void OnFireButtonPressed()
    {
        isTriggerPressed = true;
    }

    public void OnFireButtonReleased()
    {
        isTriggerPressed = false;
    }

    public void StopGame()
    {
        if (!DataHandlerScript.instance.isGameStopped)
            DataHandlerScript.instance.isGameStopped = true;

        FindObjectOfType<MusicScript>().StopMusic();
        GetComponent<CanvasGroup>().alpha = 0;
        scoreText.text = FindObjectOfType<GameManager>().GetCurrentScore().ToString();
        // gameOverCanvas.GetComponent<CanvasGroup>().alpha = 1.0f;
        gameOverCanvas.GetComponent<Animator>().SetTrigger(ANIM_GAMEOVER);
        gameOverCanvas.GetComponent<AudioSource>().Play();
        StartCoroutine(SetStatusAfterDelay(1));
    }

    public void PauseGame()
    {
        
    }

    IEnumerator SetStatusAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isGameOver = true;

        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            quitMessage.text = "";
            yield return new WaitForSeconds(0.5f);
            if (Application.isMobilePlatform)
            {
                quitMessage.text = QUIT_TOUCH;
            }
            else
            {
                quitMessage.text = QUIT_BUTTON;
            }
        }
    }

    public void OnQuitButtonPressed()
    {
        QuitGameSequence();
    }

    void QuitGameSequence()
    {
        AudioSource.PlayClipAtPoint(gameQuitSFX, Camera.main.transform.position);
        FindObjectOfType<GameManager>().ResetScore();
        // FindObjectOfType<MusicScript>().StopMusic();
        FindObjectOfType<SceneHandler>().QuitToMenu();
    }
}
