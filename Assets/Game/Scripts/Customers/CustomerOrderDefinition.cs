using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;

public class CustomerOrder : MonoBehaviour
{
    public string recipeID = "Warhammer";
    public string RecipeID => recipeID;
    public bool recipeCompleted;
    public bool activeOrder;
    public GameObject orderReceivalPoint;
    public RecipeDefinition Recipe;
    public int reward => Recipe != null && Recipe.RecipeReceivalAttempt(recipeID, out RecipeData data) ? data.Reward : 0;

    public void TakeOrder()
    {
        if (activeOrder == true)
        {
            return;
        }

        if (activeOrder == false)
        {
            StartCoroutine(Wait());
            activeOrder = true;
            List<string> recipeIDs = new List<string>(Recipe.Recipes.Keys);
            recipeID = recipeIDs[Random.Range(0, recipeIDs.Count)];
            Debug.Log(recipeID);
            Debug.Log("Order Received");
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(Random.Range(3f,15f));
    }

    public bool DataReceivalAttempt(out RecipeData data)
    {
        return Recipe.RecipeReceivalAttempt(recipeID, out data);
    }

    public bool FinishOrderAttempt(WeaponDefinition weapon)
    {
        if (activeOrder == false || weapon == null || weapon.itemID != recipeID)
        {
            return false;
        }
        recipeCompleted = true;
        activeOrder = false;
        Debug.Log("Order Completed");
        return true;
    }
}

