using UnityEngine;

public class SplitBullet : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 3f;

    [Header("Split Settings")]
    public float splitTime = 2.5f;      // 분열까지 걸리는 시간
    public int splitCount = 3;          // 분열될 탄환 개수
    public float splitAngle = 60f;      // 퍼지는 전체 각도 (부채꼴 크기)
    public GameObject childBulletPrefab; // 분열 후 생성될 탄환 프리팹

    private Rigidbody rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        // 현재 바라보는 방향(forward)으로 속도 설정
        rigidBody.linearVelocity = transform.forward * speed;
    }

    void Update()
    {
        splitTime -= Time.deltaTime;
        if (splitTime <= 0f)
        {
            Split();
        }
    }

    private void Split()
    {
        if (childBulletPrefab == null) return;

        //각도 간격 계산
         
        float angleStep = (splitCount > 1) ? splitAngle / (splitCount - 1) : 0;

        //  각도 설정  
        float startAngle = -splitAngle / 2f;

        for (int i = 0; i < splitCount; i++)
        {
            //  회전값 계산
            float currentAngle = startAngle + (i * angleStep);

            
            Quaternion rotation = transform.rotation * Quaternion.Euler(0, currentAngle, 0);

           
            Instantiate(childBulletPrefab, transform.position, rotation);
        }
         
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage();
            Destroy(gameObject);
        }
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}