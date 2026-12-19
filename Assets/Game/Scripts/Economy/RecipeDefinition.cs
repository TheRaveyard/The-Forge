using System.Collections.Generic;
using UnityEngine;
public class RecipeData
{
   public string Title_Name{ get; }
   public Dictionary<OreType, int> Ores_Required { get; }
   public int Reward{ get; }
   public RecipeData(string titleName, Dictionary<OreType, int> oresRequired, int reward)
    {
        Title_Name = titleName;
        Ores_Required = oresRequired;
        Reward = reward;
    }
}


public class RecipeDefinition : MonoBehaviour
{
    // recipes = {
        // "Warhammer" : {
            // "Name" : "Warhammer",
            // "Title_Name" : "Warhammer",
            // "Ores_Required" : {
            //     "Gold" : 0,
            //     "Copper" : 2,
            //     "Bronze" : 1
    //     }
    //    }
    // }

    public bool RecipeReceivalAttempt(string recipeID, out RecipeData recipe)
    {
       return Recipes.TryGetValue(recipeID, out recipe);
    }

    public readonly Dictionary<string, RecipeData> Recipes = new()
    {
        ["Warhammer"] = new RecipeData(
            "Warhammer", 
            new Dictionary<OreType, int>
            {
                [OreType.Gold] = 0, [OreType.Copper] = 2, [OreType.Bronze] = 1,
            },
            15
        ),

        ["Sword"] = new RecipeData(
            "Sword", 
            new Dictionary<OreType, int>
            {
                [OreType.Gold] = 1, [OreType.Copper] = 0, [OreType.Bronze] = 1,
            },
            10
        ),

        ["Spear"] = new RecipeData(
            "Spear", 
            new Dictionary<OreType, int>
            {
                [OreType.Gold] = 0, [OreType.Copper] = 3, [OreType.Bronze] = 0,
            },
            15
        ),

       ["Mace"] = new RecipeData(
            "Mace", 
            new Dictionary<OreType, int>
            {
                [OreType.Gold] = 0, [OreType.Copper] = 2, [OreType.Bronze] = 2,
            },
            20
        ),

        ["Bow"] = new RecipeData(
            "Bow", 
            new Dictionary<OreType, int>
            {
                [OreType.Gold] = 2, [OreType.Copper] = 0, [OreType.Bronze] = 0,
            },
            10
        ),
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
