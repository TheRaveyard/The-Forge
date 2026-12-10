using UnityEngine;

public class OrderDeliveryPoint : MonoBehaviour
{
    public GameObject finishedItem;
    public CustomerOrder order;
    public PlayerBalance playerBalance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        WeaponDefinition weapon = other.GetComponentInParent<WeaponDefinition>();

        PickupItem pickup = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<PickupItem>() : null;
        Debug.Log("A");
        Debug.Log(weapon);
        Debug.Log(order);
        if (pickup == null || weapon == null || order == null)
        {
            return;
        }
        
        Debug.Log("B");

        if (!order.FinishOrderAttempt(weapon))
        {
            return;
        }
        
        Debug.Log("C");

        playerBalance.AddCurrency(order.reward);
        Destroy(other.gameObject);
    }
}

