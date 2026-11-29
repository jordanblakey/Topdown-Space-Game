using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float thrustForce = 1f;
    [SerializeField] float maxSpeed = 5f;
    Rigidbody2D rb;
    Transform flame;
    public GameObject explosionEffectPrefab;

    [Header("Score Settings")]
    private float elapsedTime = 0f;
    private float score = 0f;
    private readonly float scoreMultiplier = 10f;

    [Header("UI Settings")]
    [SerializeField] PanelRenderer panelRenderer;
    private int lastVersion = -1;
    private Label scoreLabel;
    private Button restartButton;
    [SerializeField] GameObject borderController;

    [Header("Audio Settings")]
    GameObject audioManager;
    AudioSource thrusterSfx;
    AudioSource explosionSfx;

    [Header("Input System")]
    public InputAction moveForward;
    public InputAction lookPosition;

    void OnEnable()
    {
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        flame = transform.Find("Flame");
        audioManager = GameObject.Find("AudioManager");
        thrusterSfx = audioManager.transform.Find("ThrusterSFX").GetComponent<AudioSource>();
        thrusterSfx.volume = 0;
        explosionSfx = audioManager.transform.Find("ExplosionSFX").GetComponent<AudioSource>();

        moveForward.Enable();
        lookPosition.Enable();
    }

    void Update()
    {
        MovePlayer();
        UpdateScore();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        explosionSfx.Play();
        thrusterSfx.volume = 0;
        Destroy(gameObject);
        GameObject explosionInstance = Instantiate(explosionEffectPrefab, transform.position, transform.rotation);
        Destroy(explosionInstance, 1f);

        borderController.SetActive(false);
        restartButton.style.display = DisplayStyle.Flex;

        if (score > PlayerPrefs.GetInt("HighScore", 0)) {
            PlayerPrefs.SetInt("HighScore", Mathf.FloorToInt(score));
        }

        restartButton.text = $"High Score: {PlayerPrefs.GetInt("HighScore", 0)}\nRestart";
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (lastVersion == version) return;
        lastVersion = version;
        scoreLabel = root.Q<Label>("ScoreLabel");
        restartButton = root.Q<Button>("RestartButton");
        restartButton.clicked -= ReloadScene;
        restartButton.clicked += ReloadScene;
        restartButton.style.display = DisplayStyle.None;
    }

    void MovePlayer()
    {
        if (moveForward.IsPressed())
        {

            // Calculate mouse direction
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());
            Vector2 direction = (mouseWorldPosition - transform.position).normalized;

            // Rotate the player to face the mouse direction and apply thrust
            transform.up = direction;
            rb.AddForce(direction * thrustForce);
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }

            rb.totalTorque = 0f;

            flame.gameObject.SetActive(true);
            thrusterSfx.volume = 1;
        }
        else
        {
            flame.gameObject.SetActive(false);
            thrusterSfx.volume = 0;
        }
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = elapsedTime * scoreMultiplier;
        if (scoreLabel != null)
        {
            scoreLabel.text = $"Score: {Mathf.FloorToInt(score)}";
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
