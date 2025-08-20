using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int coins = 0;
    public TMP_Text coinText;
    private int health = 3;
    public TMP_Text healthText;
    public GameObject victoryScreen;

    // Start is called before the first frame update
    void Start()
    {
        coinText.text = "Coins: " + coins;
        healthText.text = "Health: " + health;
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddCoin()
    {
        coins++;
        coinText.text = "Coins: " + coins;
        Debug.Log("Coins: " + coins);
    }

    public void GameOver()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void TakeDamage()
    {
        health--;

        if (health <= 0)
        {
            health = 0;
            GameOver();
        }
        healthText.text = "Health: " + health;
        Debug.Log("Health: " + health);
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Victory()
    {
        victoryScreen.SetActive(true);
        Time.timeScale = 0;
    }
}
