using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject[] itemPrefabs;  
    public Transform fieldTransform; 

    public float spawnRate = 7f;  
    public float spawnRadius = 8f;  
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnRandomItem();
            timer = 0;
        }
    }


    void SpawnRandomItem()
    {
        if (itemPrefabs.Length == 0) return;

         
        Vector2 randomPos = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = new Vector3(randomPos.x, 0.5f, randomPos.y);

         
        int randomIndex = Random.Range(0, itemPrefabs.Length);

         
        GameObject item = Instantiate(itemPrefabs[randomIndex], spawnPos, Quaternion.identity);
        item.transform.SetParent(fieldTransform);
    }
}