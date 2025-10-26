using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class playercontroller : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    public Text CoinText;
    public Text enemyKillText;
    public Image gameOverImage;
    public Image winImage;

    private Rigidbody2D rb;
    private bool isGrounded;
    private int coinScore = 0;
    private int enemyKillCount = 0;
    private bool isGameOver = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coinScore = 0;
        enemyKillCount = 0;

        UpdateScoreText();

        if (gameOverImage != null)
            gameOverImage.enabled = false;

        if (winImage != null)
            winImage.enabled = false;
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        float moveHorizontal = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveHorizontal * speed, rb.velocity.y);
    }

    void Update()
    {
        if (isGameOver) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
void OnTriggerEnter2D(Collider2D other)
{
    if (isGameOver) return;

    if (other.CompareTag("PickUp"))
    {
        other.gameObject.SetActive(false);
        coinScore++;
        UpdateScoreText();
    }

    if (other.CompareTag("Stone"))
    {
        GameOver(); // Stoppe tout
    }
}


void GameOver()
{
    isGameOver = true;

    // Stopper tout mouvement du joueur
    rb.velocity = Vector2.zero;
    rb.bodyType = RigidbodyType2D.Static; // Rend le joueur immobile physiquement

    if (gameOverImage != null)
        gameOverImage.enabled = true;

    StartCoroutine(RestartAfterDelay(1f));
}



    IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateScoreText()
{
    if (CoinText != null)
        CoinText.text = "Score : " + coinScore.ToString();

    if (enemyKillText != null)
        enemyKillText.text = "Enemies Killed : " + enemyKillCount.ToString();

    if (enemyKillCount >= 4)
    {
        if (winImage != null)
            winImage.enabled = true;

        isGameOver = true;
        StartCoroutine(RestartAfterDelay(1f));
    }
}


    public void IncrementEnemyKillCount()
    {
		
        enemyKillCount++;
        UpdateScoreText();
    }
}
