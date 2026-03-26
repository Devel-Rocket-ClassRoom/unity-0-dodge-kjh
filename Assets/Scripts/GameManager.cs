using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public PlayerController player;

    public GameObject gameOverText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI recordText;
    public TextMeshProUGUI HpText;

    public float surviveTime;
    private bool isGameOver;

    [Header("Item Status")]
    private float itemTimer = 0f;
    private bool isSpeedUpActive = false;

    private bool isBulletSlowActive = false;
    private bool isRotateChanged = false;

    public float bulletSpeedSlow = 1f;

    private float savedRotationSpeed;

    private float originalRotationSpeed;
    //public GameObject Gameover_Text;
    //public Text Time_Text;
    //public Text Record_Text;

    //private float Survive_Time;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        surviveTime = 0f;
        isGameOver = false;
        //Survive_Time = 0f;
        //isGameOver = false;
        Field_Rotator rotator = Object.FindFirstObjectByType<Field_Rotator>();
        if (rotator != null)
        {
            savedRotationSpeed = rotator.rotationSpeed;//반전 효과 종료후 원래 속도 복구용.
        }


    }
    // Update is called once per frame
    private void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
            return;

        }
        surviveTime += Time.deltaTime;
        timeText.text = $"Time: {surviveTime:F1}";
        if (itemTimer > 0f)
        {
            itemTimer -= Time.deltaTime;
            if (itemTimer <= 0f)
            {
                EndItemEffects();// 타이머가 끝나면 효과 종료
            }

            //if (!isGameOver)
            //{
            //    Survive_Time += Time.deltaTime;
            //    Time_Text.text = "Time : " +  (int)Survive_Time;

            //}
            //else
            //{
            //    if (Input.GetKeyDown(KeyCode.R))
            //    {
            //        SceneManager.LoadScene("SampleScene");
            //    }
            //}
        }
    }

    public void EndGame()
    {
        float bestRecord = PlayerPrefs.GetFloat("BestRecord", 0f);

        isGameOver = true;
        gameOverText.SetActive(true);
         
        if(surviveTime > bestRecord)
        {
            bestRecord = surviveTime;
            PlayerPrefs.SetFloat("BestRecord", bestRecord);
        }
        recordText.text = $"Best Record: {bestRecord:F1}";

        //recordText.text = $"Best Record: {bestRecord:F1}";
        //Gameover_Text.SetActive(true);

        //float bestTime = PlayerPrefs.GetFloat("BestTime");
        //if (Survive_Time > bestTime)
        //{
        //    bestTime = Survive_Time;
        //    PlayerPrefs.SetFloat("BestTime", bestTime);

        //}

        //Record_Text.text = "Best Time : " + (int)bestTime;

    }
    public void UpdateHpText(float hp)
    {
        HpText.text = $"HP: {hp:F1}";
    }

    
    void ClearAllBullets()
    {
         
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");

         
        foreach (GameObject b in bullets)
        {
            Destroy(b);
        }

        Debug.Log("모든 탄환이 제거되었습니다!");
    }

    public void ActivateItem(ItemType type, float duration)
    {
        itemTimer = duration; // 타이머 초기화

        switch (type)
        {
            case ItemType.BulletSlow:  
                isBulletSlowActive = true;
                bulletSpeedSlow = 0.5f; //  50%로 감소
                Debug.Log($"[BulletSlow] 활성화됨 — bulletSpeedSlow = {bulletSpeedSlow}");
                break;
            case ItemType.SpeedUp:
                isSpeedUpActive = true;
                Object.FindFirstObjectByType<PlayerController>()?.SetSpeed(8.5f);
                break;

            case ItemType.RotateChange:
                isRotateChanged = true;
                Field_Rotator rotator = Object.FindFirstObjectByType<Field_Rotator>();
                if (rotator != null)
                {
                    originalRotationSpeed = rotator.rotationSpeed;
                    rotator.rotationSpeed *= -2f;
                }
                break;

            case ItemType.ClearAll:
                ClearAllBullets();
                break;
        }
    }

    void EndItemEffects()
    {
         
        if (isSpeedUpActive)
        {
            player?.SetSpeed(10f);
            isSpeedUpActive = false;
        }

         
        if (isBulletSlowActive)
        {
            bulletSpeedSlow = 1f; //  (1배)로 복구
            isBulletSlowActive = false;
            Debug.Log($"[BulletSlow] 비활성화됨 — bulletSpeedSlow = {bulletSpeedSlow} 으로 복구");
        }


        if (isRotateChanged)
        {
            Field_Rotator rotator = Object.FindFirstObjectByType<Field_Rotator>();
            if (rotator != null)
            {
                // 10f라는 고정값 대신, 아까 기억해둔 원래 속도로 복구합니다!
                rotator.rotationSpeed = savedRotationSpeed;
            }
            isRotateChanged = false;
        }

        Debug.Log("아이템 효과가 종료되었습니다.");
    }

}

