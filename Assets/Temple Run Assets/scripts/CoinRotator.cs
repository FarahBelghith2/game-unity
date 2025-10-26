using UnityEngine;

public class CoinRotator : MonoBehaviour
{
    public float rotationSpeed = 10f;

    void Update()
    {
        transform.Rotate(13f, 0f, rotationSpeed * Time.deltaTime);
    }
}
