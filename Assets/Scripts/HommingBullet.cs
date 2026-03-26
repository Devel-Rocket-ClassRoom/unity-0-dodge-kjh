using UnityEngine;

public class HommingBullet : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3f;          // 탄환 속도
    public float rotationSpeed = 200f; // 초당 회전 각도 (유도 성능)
    public float lifeTime = 5f;       // 너무 오래 쫓아오면 안되니 자동 파괴

    public float homingDuration = 3f; // 유도 지속 시간

    private float homingTimer = 0f; // 유도 타이머
    private Transform target;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // "Player" 태그를 가진 오브젝트를 타겟으로 설정
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }

        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        homingTimer += Time.fixedDeltaTime;

         //타겟이 있을 때만 회전
        if (homingTimer < homingDuration && target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            // 타겟 방향으로 서서히 회전
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
        }

        //정면 향해 이동
        rb.linearVelocity = transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>()?.TakeDamage();
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}