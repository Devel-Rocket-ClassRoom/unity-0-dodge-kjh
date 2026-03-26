using UnityEngine;

public enum ItemType
{
    BulletSlow,
    SpeedUp,
    RotateChange,
    ClearAll
}

public class Item : MonoBehaviour
{
    public ItemType itemType;
    public float duration = 5f; // Duration of the item's effect in seconds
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
        if (other.CompareTag("Player"))
        {
            Debug.Log($"{itemType} 아이템 획득!");
             
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.ActivateItem(itemType, duration);
            }
            Destroy(gameObject);
        }
    }
}
