using UnityEngine;

public class PlayerStomp : MonoBehaviour
{
    public Rigidbody2D rb;
    public float bounceForce = 10f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ennemi"))
        {
            Destroy(other.gameObject); // Tue l’ennemi
            rb.velocity = new Vector2(rb.velocity.x, bounceForce); // Rebond
        }
    }
}
