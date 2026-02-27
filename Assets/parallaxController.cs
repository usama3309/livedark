using UnityEngine;

public class parallaxController : MonoBehaviour
{

    public Transform player;  // Reference to the player
    Vector3 camStartPos;
    float distance;

    GameObject[] backgrounds;
    Material[] mat;
    float[] backSpeed;

    float farthestBack;

    [Range(0.01f, 0.05f)]
    public float parallaxSpeed;

    private float screenWidth;

    void Start()
    {
        camStartPos = Camera.main.transform.position;
        int backCount = transform.childCount;
        mat = new Material[backCount];
        backSpeed = new float[backCount];
        backgrounds = new GameObject[backCount];

        // Get the screen width based on camera's orthographic size
        screenWidth = Camera.main.orthographicSize * 2 * Screen.width / Screen.height;

        for (int i = 0; i < backCount; i++)
        {
            backgrounds[i] = transform.GetChild(i).gameObject;
            mat[i] = backgrounds[i].GetComponent<Renderer>().material;
        }
        BackSpeedCalculator(backCount);
    }

    void BackSpeedCalculator(int backCount)
    {
        for (int i = 0; i < backCount; i++)
        {
            if ((backgrounds[i].transform.position.z - player.position.z) > farthestBack)
            {
                farthestBack = backgrounds[i].transform.position.z - player.position.z;
            }
        }

        for (int i = 0; i < backCount; i++)
        {
            backSpeed[i] = 1 - (backgrounds[i].transform.position.z) / farthestBack;
        }
    }

    void LateUpdate()
    {
        distance = player.position.x - camStartPos.x;

        // Update the parallax background’s position based on the player
        transform.position = new Vector3(player.position.x, transform.position.y, 0);

        // Check and reset the background when it moves off-screen
        for (int i = 0; i < backgrounds.Length; i++)
        {
            // If background goes off-screen on the left, move it to the right
            if (backgrounds[i].transform.position.x < player.position.x - screenWidth)
            {
                float newPosX = backgrounds[i].transform.position.x + screenWidth * 2; // Reset background to the right side
                backgrounds[i].transform.position = new Vector3(newPosX, backgrounds[i].transform.position.y, backgrounds[i].transform.position.z);
            }

            // Move the background based on the parallax effect
            float speed = backSpeed[i] * parallaxSpeed;
            mat[i].SetTextureOffset("_MainTex", new Vector2(distance, 0) * speed);
        }
    }
}
