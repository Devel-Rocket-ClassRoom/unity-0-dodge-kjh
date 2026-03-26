using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab; // Prefab of the bullet to spawn
    public GameObject spreadPrefab; // Prefab of the spread bullet to spawn
    public GameObject homming;

    [Header("Spawn Time Range")]
    public float spawnRateMin = 1.5f;
    public float spawnRateMax = 3.0f;
    [Header("Angle Settings")]
    public float angleMaxRange = 0f;
    public float angleMinRange = 0f;
   
     

    private float angleRange;

    private Transform target;

    private float spawnRate;
    private float timeAfterSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if (go != null) { target = go.transform; }
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
        angleRange = Random.Range(angleMinRange, angleMaxRange);


    }

    // Update is called once per frame
    // BulletSpawner.cs의 Update 내부 수정
    void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            angleRange = Random.Range(angleMinRange, angleMaxRange);

            // 랜덤하게 탄환 종류 선택 (0: 일반, 1: 분열, 2: 유도)
            int randomChoice = Random.Range(0, 3);
            GameObject selectedPrefab = null;

            if (randomChoice == 0) selectedPrefab = bulletPrefab;
            else if (randomChoice == 1) selectedPrefab = spreadPrefab;
            else selectedPrefab = homming;

            if (selectedPrefab != null)
            {
                GameManager gm = Object.FindFirstObjectByType<GameManager>();
                float currentSlowValue = (gm != null) ? gm.bulletSpeedSlow : 1f;
                Debug.Log($"[BulletSpawner] 탄환 생성 — GameManager.bulletSpeedSlow = {currentSlowValue} (1이면 감속 미적용 중)");

                GameObject bulletGo = Instantiate(selectedPrefab, transform.position, transform.rotation);

                if (target != null)
                {
                    bulletGo.transform.LookAt(target);
                    // 유도탄은 날아가면서 방향을 바꿀 테니 초기 angleRange를 0으로 주는 게 좋습니다.
                    float finalAngle = (randomChoice == 2) ? 0 : angleRange;
                    bulletGo.transform.Rotate(0f, finalAngle, 0f);
                }
            }
        }
    }



    public void SpawnRate()
    {
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);   
    }

     
}
