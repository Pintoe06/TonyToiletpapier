using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public TMP_Text coinCounter;
    private PickUpSystem pickUpSystem;
    void Awake()
    {
        coinCounter = GetComponent<TMP_Text>();
        pickUpSystem = GetComponent<PickUpSystem>();
        coinCounter = GameObject.FindWithTag("CoinCounter").GetComponent<TMP_Text>();

        pickUpSystem.pickUpEvent += AddCount;
    }

    public void AddCount()
    {
        int count = GetCurrentCount() + 1;
        coinCounter.text = count.ToString() + " x";
    }

    private int GetCurrentCount()
    {
        string[] words = coinCounter.text.Split(' ');

        if (int.TryParse(words[0], out int count))
        {
            return count;
        }

        return 0;
    }
}
