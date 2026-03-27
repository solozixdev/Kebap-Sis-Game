using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
    private SpriteRenderer sr;
    private Camera cam;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        Scale();
    }

    void Scale()
    {
        float worldHeight = cam.orthographicSize * 2f;
        float worldWidth = worldHeight * Screen.width / Screen.height;

        float spriteHeight = sr.sprite.bounds.size.y;
        float spriteWidth = sr.sprite.bounds.size.x;

        transform.localScale = new Vector3(
            worldWidth / spriteWidth,
            worldHeight / spriteHeight,
            1f
        );
    }
}