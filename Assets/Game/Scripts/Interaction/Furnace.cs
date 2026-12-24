using UnityEngine;
using UnityEngine.UIElements;
[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]

public class Furnace : MonoBehaviour
{
    public int goldCount;
    public int copperCount;
    public int bronzeCount;
    public bool isComplete => goldCount >= requiredGold && copperCount >= requiredCopper && bronzeCount >= requiredBronze;
    private int requiredGold;
    private int requiredBronze;
    private int requiredCopper;
    public CustomerOrder order;
    public GameObject unfinishedItemPrefab;

    public Transform spawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (order == null || !order.DataReceivalAttempt(out RecipeData data))
        {
            return;
        }
        requiredGold = GiveRequired(data, OreType.Gold);
        requiredBronze = GiveRequired(data, OreType.Copper);
        requiredCopper = GiveRequired(data, OreType.Bronze);

        Debug.Log(requiredGold);
        Debug.Log(requiredBronze);
        Debug.Log(requiredCopper);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void SpawnUnfinishedItem()
    {
        GameObject unfinishedItem = Instantiate(unfinishedItemPrefab, spawnPoint.position, spawnPoint.rotation);
        (bronzeCount, copperCount, goldCount) = (0, 0, 0);
    }
    private void OnTriggerStay(Collider other)
    {
        TryAccept(other);
    }
    private void OnTriggerEnter(Collider other)
    {
        TryAccept(other);
    }
    private void TryAccept(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body == null)
        {
            return;
        }
        if (!body.TryGetComponent(out MaterialDefinition material) ||
            !material.isActiveAndEnabled ||
            !body.TryGetComponent(out PickupItem item) ||
            !item.isActiveAndEnabled || item.IsHeld)
            return;
        switch (material.Type)
        {
            case OreType.Gold:
                if (goldCount >= requiredGold)
                {
                    return;
                }
                goldCount++; //goldCount = goldCount + 1;
                break;
            case OreType.Bronze:
                if (bronzeCount >= requiredBronze)
                {
                    return;
                }
                bronzeCount++;
                break;
            case OreType.Copper:
                if (copperCount >= requiredCopper)
                {
                    return;
                }
                copperCount++;
                break;
            default:
                return;
        }
        
        Destroy(other.attachedRigidbody.gameObject);
        if (isComplete)
        {
            SpawnUnfinishedItem();
        }
    }

    private int GiveRequired(RecipeData data, OreType type)
    {
        return data.Ores_Required.TryGetValue(type, out int amount)?amount:0;
    }
}


