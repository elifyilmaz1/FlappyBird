using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BirdController : MonoBehaviour
{
    public float jumpForce;
    public Rigidbody2D rb;
    private int Score;
    public  TMP_Text ScoreText;
    public GameObject GameOverPanel;
    
    void Start()
    {
        Time.timeScale = 1;
    }
    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up *jumpForce;
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Score")
        {
            Score++;
            ScoreText.text=Score.ToString();
        }
    }
    public void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag == "Death")
        {
            Time.timeScale = 0;
            GameOverPanel.SetActive(true);
        }
    }
    public void restart() {
        SceneManager.LoadScene(0);
    }

}