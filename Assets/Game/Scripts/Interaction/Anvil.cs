using UnityEngine;

public class Anvil : MonoBehaviour
{
    public float requiredDistance = 5f;
    public float currentDistance;
    public bool inRange;
    public Transform playerPosition;
    public Transform itemReturnPosition;
    public int keysPressed = 0;
    public int keysNeeded = 3;
    private bool minigameCompleted = false;

    public bool full;
    public Transform placementPoint;
    public GameObject finishedItemPrefab;
    public GameObject unfinishedItem;

    void Start()
    {

    }

    void Update()
    {
        currentDistance = Vector3.Distance(playerPosition.position, transform.position);
        CheckDistance();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryAccept(other);
    }

    private void TryAccept(Collider other)
    {
        if (other == null || full)
        {
            return;
        }

        Rigidbody body = other.attachedRigidbody;
        if (body == null)
        {
            return;
        }

        if (!body.TryGetComponent(out PickupItem item) ||
            !item.isActiveAndEnabled ||
            item.IsHeld)
        {
            return;
        }

        if (unfinishedItem == null ||
            body.gameObject.name != unfinishedItem.name + "(Clone)")
        {
            return;
        }

        body.position = placementPoint.position;
        body.rotation = placementPoint.rotation;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.useGravity = false;
        body.isKinematic = true;
        body.transform.SetParent(placementPoint, false);
        body.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        full = true;
        unfinishedItem = body.gameObject;
    }

    private void CheckDistance()
    {
        if (currentDistance <= requiredDistance)
        {
            inRange = true;
            StartMinigame();
        }
        else
        {
            inRange = false;
        }
    }

    private void StartMinigame()
    {
        if (inRange && full)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                keysPressed++;

                if (keysPressed >= 3)
                {
                    GiveFinishedItem();
                }
            }
        }
    }

    private void GiveFinishedItem()
    {
        Instantiate(finishedItemPrefab, itemReturnPosition.position, itemReturnPosition.rotation);

        Destroy(unfinishedItem);

        keysPressed = 0;
        full = false;
    }
}