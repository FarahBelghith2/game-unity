using UnityEngine;

public class EnemyKillZone : MonoBehaviour
{
    public float bounceForce = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ennemi"))
        {
            Destroy(collision.gameObject);

            Rigidbody2D playerRb = GetComponentInParent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.velocity = new Vector2(playerRb.velocity.x, bounceForce);
            }

            playercontroller pc = GetComponentInParent<playercontroller>();
            if (pc != null)
            {
                pc.IncrementEnemyKillCount(); 
            }
        }
    }
}
