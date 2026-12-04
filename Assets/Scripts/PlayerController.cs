using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public GameObject NextLevelButton;
    public GameObject RetryButton;
    public GameObject ExitGameButton;
    public GameObject Results;
    public TextMeshProUGUI FinalTime;
    public TextMeshProUGUI HighScore;
    public AudioSource SFX;
    public AudioClip WinSound;
    public AudioClip LossSound;
    public AudioClip CollectSound;
    private int count;
    private int totalCollectibles;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        count = 0;

        ExitGameButton.SetActive(false);
        RetryButton.SetActive(false);
        NextLevelButton.SetActive(false);
        if (Results != null)
        {
            Results.SetActive(false);
        }
        

        totalCollectibles = GameObject.FindGameObjectsWithTag("PickUp").Length;
        Debug.Log("Total collectibles: " + totalCollectibles);


        winTextObject.SetActive(false);
        SetCountText();
        if (SceneManager.GetActiveScene().name == "Level 1")
        {
            HighScoreManager.Instance.StartRun();
        }
    }



    void SetCountText()
    {
        countText.text = "Tokens: " + count.ToString() + "/" + totalCollectibles;
        if (count >= totalCollectibles)
        {
            winTextObject.SetActive(true);
            foreach (GameObject Enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(Enemy);
             }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (SceneManager.GetActiveScene().name == "Level 2")
            {
                ShowResults();
                ExitGameButton.SetActive(true);
                SFX.PlayOneShot(WinSound);
            }
            else
            {
                NextLevelButton.SetActive(true);
                ExitGameButton.SetActive(true);
                SFX.PlayOneShot(WinSound);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            SFX.PlayOneShot(CollectSound);

            count = count + 1;
            

            SetCountText();
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(GameObject.FindGameObjectWithTag("Player"));

            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            RetryButton.SetActive(true);
            ExitGameButton.SetActive(true);
            SFX.PlayOneShot(LossSound);
        }
    }

    public void NextLevel()
    {
        SceneManager.LoadScene("Level 2");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void ShowResults()
    {
        HighScoreManager.Instance.FinishRun();

        FinalTime.text = "Your time: " +
            HighScoreManager.FormatTime(
                HighScoreManager.Instance.elapsedTime);

        HighScore.text = "Best Times:\n" +
            HighScoreManager.Instance.GetHighScores();
        Results.SetActive(true);
        FinalTime.gameObject.SetActive(true);
        HighScore.gameObject.SetActive(true);
    }
}