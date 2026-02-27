using UnityEngine;

public class parallax : MonoBehaviour
{

    public Transform player;
    public float parallaxSpeed = 0.02f;

    private Material mat;
    private float startX;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
        startX = player.position.x;
    }

    void LateUpdate()
    {
        float deltaX = player.position.x - startX;
        mat.mainTextureOffset = new Vector2(deltaX * parallaxSpeed, 0f);
    }
}
