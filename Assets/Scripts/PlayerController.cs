using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerController : MonoBehaviour
{

    public float speed = 0;
    public Rigidbody rb;
    float xInput;
    float yInput;

    int score = 0;
    public int winScore;
    public GameObject winText;
    int count = 0;
    public GameObject GM;
    GameManager gm;

    public GameObject loseText;
    public string nextScene;

    private void Awake()
    {
        gm = GM.GetComponent<GameManager>();
        score = GameManager.carryScore;
        gm.score = score;
    }

    private void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        rb.AddForce(xInput * speed, 0.0f, yInput * speed);

        if (transform.position.y < -5f)
        {
            gm.saveHighScore();
            GameManager.carryScore = 0;
            SceneManager.LoadScene("Level_1");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "coin")
        {
            score++;
            gm.score = score;
            count++;
            other.gameObject.SetActive(false);
            gm.saveHighScore();
        }
        if (count >= winScore)
        {
            winText.SetActive(true);
            if (nextScene != "")
            {
                gm.LoadAfterDelay(nextScene, score);
            }
            gameObject.SetActive(false);
            GameObject.FindGameObjectWithTag("enemy").SetActive(false);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            score--;

            if (score < 0)
            {
                collision.gameObject.SetActive(false);
                gameObject.SetActive(false);
                loseText.SetActive(true);
                gm.LoadAfterDelay("Level_1", 0);
            }
            else
            {
                gm.score = score;
            }
        }
    }
}