using System.Data.Common;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;

public class CustomerOrder : MonoBehaviour
{
    public string recipeID = "Warhammer";
    public bool recipeCompleted;
    public bool activeOrder;
    public GameObject orderReceivalPoint;
    public RecipeDefinition Recipe;
    public int reward => Recipe != null && Recipe.RecipeReceivalAttempt(recipeID, out RecipeData data) ? data.Reward : 0;
    public bool FinishOrderAttempt(WeaponDefinition weapon)
    {
        recipeCompleted = true;
        Debug.Log("Order Completed");
        return true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(reward);
        Debug.Log(Recipe);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TakeOrder()
    {
        if (activeOrder == true)
        {
            return;
        }

        if (activeOrder == false)
        {
            
        }
    }

}

