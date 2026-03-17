using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float thoiGianChoPhepVeDich = 30f;
    public bool ketThucGame = false;
    public bool winGame = false;
    private static GameManager instance;
    public GameObject gameOverObject;
    public GameObject timeGameObject;
    public GameObject winGameObject;
    [SerializeField]
    private float thoiGianHoiKhiQuaCheckPoint = 31f;
    public int diem = 0;
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public TMP_Text finalScoreWinText;


    public static GameManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameManager>();
                if (instance == null)
                {
                    GameObject gameManagerGameObject = new GameObject("GameManager");
                    instance = gameManagerGameObject.AddComponent<GameManager>();
                }
            }
            return instance;
        }
    }

    private void Update()
    {
       if(!ketThucGame)
        {
            thoiGianChoPhepVeDich -= Time.deltaTime;
            Debug.Log(thoiGianChoPhepVeDich);
            if (thoiGianChoPhepVeDich <= 0)
            {
                ketThucGame = true;

                timeGameObject.SetActive(false);
                gameOverObject.SetActive(true);

                finalScoreText.text = "Final Score: " + diem;
            }
        }

       if(winGame)
        {
            timeGameObject.SetActive(false);   // Ẩn UI đếm giờ
            winGameObject.SetActive(true);     // Hiện UI Win Game

            finalScoreWinText.text = "Final Score: " + diem;
        }
    }

    public void KetThucGame()
    {
        ketThucGame = true;
    }

    public void QuaCheckPoint()
    {
        if (!ketThucGame)
        {
            thoiGianChoPhepVeDich = thoiGianHoiKhiQuaCheckPoint;
            diem += 50;

            scoreText.text = "Score: " + diem;

            Debug.Log("Checkpoint reached");
            Debug.Log("Score: " + diem);
        }

    }

    public void QuaWinPoint()
    {
        if(!ketThucGame)
        {
            winGame = true;
        }
    }

}
