using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    //Variables
    [SerializeField] Rigidbody2D rb;
    [SerializeField] Animator playerAnim;
    [SerializeField] Vector2 rightwards;
    [SerializeField] Vector2 leftwards;
    [SerializeField] Vector2 upwards;
    [SerializeField] Vector2 downwards;
    [SerializeField] public float maxHP;
    [SerializeField] public float currentHP;
    [SerializeField] public int collectableAmount;
    [SerializeField] UIManager uIManager;
    [SerializeField] private int winAmount;


    //Events

    private void Start()
    {
        if (Time.timeScale < 1)
        {
            Time.timeScale = 1;
        }
    }
    private void Update()
    {
        PlayerMovementLogic();
        TakeDamageOverTime();
        PauseUnpauseGame();
        WinTheGame();
        LoseTheGame();

    }

    private void FixedUpdate()
    {
        PlayerMovementPhysics();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Collectable>())
        {
            if (collision.gameObject.GetComponent<Collectable>().isRefreshment)
            {
                collision.gameObject.GetComponent<Collectable>().CollectCollectable();
                currentHP += 20;
                if (currentHP > maxHP)
                {
                    currentHP = maxHP;
                }
            }
            else
            {
                collision.gameObject.GetComponent<Collectable>().CollectCollectable();
                collectableAmount++;
                uIManager.UpdateCollectables();
            }
        }
    }
    //Methods
    void PlayerMovementLogic()
    {
        bool isWalking = false;

        if (Input.GetKey(KeyCode.A))
        {
            isWalking = true;
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, 90);
        }
        else if (Input.GetKey(KeyCode.W))
        {
            isWalking = true;
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, 0);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            isWalking = true;
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, -90);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            isWalking = true;
            playerAnim.transform.localEulerAngles = new Vector3(0, 0, -180);
        }

        playerAnim.SetBool("walk", isWalking);
    }

    void PlayerMovementPhysics()
    {
        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(leftwards);
        }
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(upwards);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(rightwards);
        }
        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(downwards);
        }

    }

    void TakeDamageOverTime()
    {
        if (currentHP > 0)
        {
            currentHP -= Time.deltaTime * 10;

        }
    }

    void PauseUnpauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
                uIManager.pausePanel.SetActive(true);
                return;

            }
            if (Time.timeScale == 0)
            {
                Time.timeScale = 1;
                uIManager.pausePanel.SetActive(false);

            }
        }

    }

    void WinTheGame()
    {
        if (collectableAmount == winAmount)
        {
            Time.timeScale = 0;
            uIManager.winPanel.SetActive(true);
        }
    }

    void LoseTheGame()
    {
        if (currentHP <= 0)
        {
            Time.timeScale = 0;
            uIManager.losePanel.SetActive(true);
        }
    }

    //Button functions
    public void ResumeGame()
    {
        Time.timeScale = 1;
        uIManager.pausePanel.SetActive(false);

    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
