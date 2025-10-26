using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float moveSpeed = 12f;

    void Update()
    {
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
    }
}