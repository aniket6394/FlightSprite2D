using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public InputAction moveForward;
    public InputAction lookPosition;

    public GameObject boosterFlame;
    public GameObject explosion;

    private Button restart;
    private Label highScore;
    private Label scoreText;

    public UIDocument uidocument;

    private float elapsedTime = 0f;
    private int maxScore = 0;
    private float score = 0f;

    public float thrustForce = 1f;
    public float maxSpeed = 5f;
    public float scoreMultiplier = 10f;

    private Rigidbody2D rb;

    void Start()
    {
        moveForward.Enable();
        lookPosition.Enable();

        rb = GetComponent<Rigidbody2D>();

        scoreText = uidocument.rootVisualElement.Q<Label>("ScoreLabel");
        restart = uidocument.rootVisualElement.Q<Button>("RestartButton");
        highScore = uidocument.rootVisualElement.Q<Label>("HighScore");

        restart.style.display = DisplayStyle.None;
        highScore.style.display = DisplayStyle.None;

        restart.clicked += ReloadScene;

        maxScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = "Score : " + score;

        // 🔥 Movement using new Input System
        if (moveForward.IsPressed())
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());
            mousePos.z = 0f;

            Vector2 direction = (mousePos - transform.position).normalized;

            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }

        // 🔥 Flame ON/OFF
        if (moveForward.WasPressedThisFrame())
        {
            boosterFlame.SetActive(true);
        }
        else if (moveForward.WasReleasedThisFrame())
        {
            boosterFlame.SetActive(false);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        Instantiate(explosion, transform.position, transform.rotation);

        maxScore = Math.Max(maxScore, (int)score);
        PlayerPrefs.SetInt("HighScore", maxScore);
        PlayerPrefs.Save();

        highScore.text = "High Score : " + maxScore;
        highScore.style.display = DisplayStyle.Flex;
        restart.style.display = DisplayStyle.Flex;
    }
}