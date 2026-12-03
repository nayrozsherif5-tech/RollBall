using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Text st;
    int playerScore;
    public Text ht;
    int highScore;

    // The memory box: it keeps its value when a new scene loads
    public static int carryScore = 0;

    public int score
    {
        get { return playerScore; }
        set
        {
            playerScore = value;
            st.text = "Score: " + playerScore;
        }
    }

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt("HighScore");
        ht.text = "High Score: " + highScore;
    }

    public void saveHighScore()
    {
        if (playerScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", playerScore);
            ht.text = "High Score: " + playerScore;
        }
    }

    public void LoadAfterDelay(string sceneName, int scoreForNextScene)
    {
        Debug.Log("LoadAfterDelay called, going to: " + sceneName);
        StartCoroutine(WaitAndLoad(sceneName, scoreForNextScene));
    }

    IEnumerator WaitAndLoad(string sceneName, int scoreForNextScene)
    {
        yield return new WaitForSeconds(5f);
        Debug.Log("5 seconds passed, loading " + sceneName);
        carryScore = scoreForNextScene;
        SceneManager.LoadScene(sceneName);
    }
}