using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rigidBody;
    private MeshRenderer meshRenderer;

    [Header("Movement")]
    private float speed = 5f;

    [Header("Health")]
    public float maxHealth = 10f;
    public float health;
    [Header("Invincible Timer")]
    public float isInvincibleSetTime = 2f;
    [Header("Timer")]
    private float currentInvincibleTimer = 0f;
    private float blinkTimer = 0f;  
    public float blinkInterval = 0.2f;

    private bool isInvincible = false;
    public GameManager gameManager;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
         
        rigidBody = GetComponent<Rigidbody>();
        meshRenderer = GetComponent<MeshRenderer>();
        rigidBody.freezeRotation = true;
        health = maxHealth;

        if (gameManager != null)
        {
            gameManager.UpdateHpText(health);
        }

    }

    // Update is called once per frame
    private void Update()
    {
        Movement();
        InvincibleControl();



    }

    public void Movement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(h, 0f, v);

        direction = Vector3.ClampMagnitude(direction, 1f);

        rigidBody.linearVelocity = direction * speed;
    }
    public void OnDie()
    {
        gameObject.SetActive(false);
        gameManager.EndGame();
    }
    public void TakeDamage()
    {
        if(isInvincible || health <= 0) return;
        health--;
        Debug.Log($"Player Health: {health}");

        if(gameManager != null) gameManager.UpdateHpText(health);
        
        if(health <= 0)
        {
            OnDie();
            return;
        }
         
        isInvincible = true;
        currentInvincibleTimer = isInvincibleSetTime;
        blinkTimer = blinkInterval;
        

    }

    public void InvincibleControl()
    {
        if (!isInvincible) return;

        currentInvincibleTimer -= Time.deltaTime;
        blinkTimer -= Time.deltaTime;

        if(blinkTimer <= 0f)
        {
            meshRenderer.enabled = !meshRenderer.enabled; //토글 방식
            blinkTimer = blinkInterval;
        }
        if(currentInvincibleTimer <= 0f)
        {
            isInvincible = false;
            meshRenderer.enabled = true; //보이지 않게 하는 것을 방지 
            currentInvincibleTimer = 0f;
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }



}


