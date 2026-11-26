using System.Collections;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject goldPrefab;
    public Transform goldSpawnPoint;

    public GameObject bronzePrefab;
    public Transform bronzeSpawnPoint;

    public GameObject copperPrefab;
    public Transform copperSpawnPoint;

    public float respawnTime = 5f;

    private GameObject currentGold;
    private GameObject currentBronze;
    private GameObject currentCopper;

    private bool respawningGold;
    private bool respawningBronze;
    private bool respawningCopper;

    void Start()
    {
        currentGold = Instantiate(goldPrefab, goldSpawnPoint.position, goldSpawnPoint.rotation);
        currentBronze = Instantiate(bronzePrefab, bronzeSpawnPoint.position, bronzeSpawnPoint.rotation);
        currentCopper = Instantiate(copperPrefab, copperSpawnPoint.position, copperSpawnPoint.rotation);
    }

    void Update()
    {
        if (currentGold == null && !respawningGold)
        {
            StartCoroutine(RespawnGold());
        }

        if (currentBronze == null && !respawningBronze)
        {
            StartCoroutine(RespawnBronze());
        }

        if (currentCopper == null && !respawningCopper)
        {
            StartCoroutine(RespawnCopper());
        }
    }

    IEnumerator RespawnGold()
    {
        respawningGold = true;
        yield return new WaitForSeconds(respawnTime);
        currentGold = Instantiate(goldPrefab, goldSpawnPoint.position, goldSpawnPoint.rotation);
        respawningGold = false;
    }

    IEnumerator RespawnBronze()
    {
        respawningBronze = true;
        yield return new WaitForSeconds(respawnTime);
        currentBronze = Instantiate(bronzePrefab, bronzeSpawnPoint.position, bronzeSpawnPoint.rotation);
        respawningBronze = false;
    }

    IEnumerator RespawnCopper()
    {
        respawningCopper = true;
        yield return new WaitForSeconds(respawnTime);
        currentCopper = Instantiate(copperPrefab, copperSpawnPoint.position, copperSpawnPoint.rotation);
        respawningCopper = false;
    }
}
