using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Panel name: " + pausePanel.name + " | active in scene: " + pausePanel.activeInHierarchy);
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;       // unfreeze BEFORE loading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Cancel()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;       // unfreeze, same score and position
    }

    public void Quit()
    {
        Debug.Log("Quit");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // stops Play mode in the editor
#else
    Application.Quit();                                 // closes the real game
#endif
    }

  
}