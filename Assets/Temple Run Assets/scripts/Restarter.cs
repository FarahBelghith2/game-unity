using UnityEngine;
using UnityEngine.SceneManagement;

public class Restarter : MonoBehaviour
{
    public float stompThreshold = -3f; // vitesse Y pour considérer un saut sur l'ennemi

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb.velocity.y < stompThreshold)
            {
                // Le joueur a sauté sur l'ennemi : tuer l'ennemi
                Destroy(gameObject);

                // Rebond du joueur
                playerRb.velocity = new Vector2(playerRb.velocity.x, 10f);

                // Incrémenter score si nécessaire
                playercontroller pc = collision.gameObject.GetComponent<playercontroller>();
                if (pc != null)
                {
                    pc.IncrementEnemyKillCount();
                }
            }
            else
            {
                // Le joueur est touché par l'ennemi : game over
                playercontroller pc = collision.gameObject.GetComponent<playercontroller>();
                if (pc != null)
                {
                    pc.SendMessage("GameOver");
                }
            }
        }
    }
}
