using Unity.VisualScripting;
using UnityEngine;

public class ItemSpawner1 : MonoBehaviour
{

    public GameObject itemPrefb; // The prefab of the item to spawn
    public GameObject itemPrefab2;

    public float spawnRateMin = 1.5f;
    public float spawnRateMax = 3.0f;

    public float angleMaxRange = 0f;
    public float angleMinRange = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        spawnRateMax = Random.Range(spawnRateMin, spawnRateMax);
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
