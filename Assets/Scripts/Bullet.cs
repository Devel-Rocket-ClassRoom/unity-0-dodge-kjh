using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody rigidBody;
    // private void Awake()
    //{
    //    rigidBody = GetComponent<Rigidbody>();
    //}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;
        Debug.Log($"[Bullet] 실제 발사 속도 = {speed} (GameManager.bulletSpeedSlow 미적용 시 기본값 유지됨)");

        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
             
            
            if (player != null) player.TakeDamage();
        }
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }


    }

}
