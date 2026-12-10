using System.Runtime;
using UnityEngine;

public sealed class PlayerBalance : MonoBehaviour
{
    public int currency = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public int CurrentBalance()
    {
        Debug.Log(currency);
        return currency;
    }

    public void AddCurrency(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        currency += amount;
        Debug.Log(amount);
    }

    public void SubtractCurrency(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        currency -= amount;
        Debug.Log(amount);
    }
}
