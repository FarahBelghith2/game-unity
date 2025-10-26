using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float scrollSpeed = 0.1f;
    private Material mat;
    private Vector2 offset;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null && renderer.material != null && renderer.material.mainTexture != null)
        {
            mat = renderer.material;
            mat.mainTexture.wrapMode = TextureWrapMode.Repeat;
        }
        else
        {
            Debug.LogError("Erreur : Renderer, Material ou Texture manquant sur l'objet " + gameObject.name);
        }
    }

    void Update()
    {
        if (mat != null)
        {
            offset.x += scrollSpeed * Time.deltaTime;
            mat.mainTextureOffset = offset;
        }
    }
}
