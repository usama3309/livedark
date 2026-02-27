using UnityEngine;
using TMPro;

public class Coins : MonoBehaviour
{

    public int coin;
    public TMP_Text coinText;


    // Update is called once per frame
    void Update()
    {
        coinText.text=coin.ToString();

    }
}
