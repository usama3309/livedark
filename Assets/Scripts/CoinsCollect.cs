using UnityEngine;

public class CoinsCollect : MonoBehaviour
{


    public Coins coinmanager;
    public GameObject soundObject;
    // Call this method to play
    private void OnTriggerEnter2D(Collider2D collision)
    {
        coinmanager.coin += 1;
        soundObject.GetComponent<AudioSource>().Play();
        Destroy(this.gameObject);
    }
}
