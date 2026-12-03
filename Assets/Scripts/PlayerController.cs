using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    public AudioClip collectSound;
    private AudioSource audioSource;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public GameObject NextLevelButton;
    public GameObject RetryButton;
    public GameObject ExitGameButton;
    public GameObject resultsPanel;
    public TextMeshProUGUI finalTimeText;
    public TextMeshProUGUI highScoreText;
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

        totalCollectibles = GameObject.FindGameObjectsWithTag("PickUp").Length;
        Debug.Log("Total collectibles: " + totalCollectibles);

        audioSource = GetComponent<AudioSource>();

        winTextObject.SetActive(false);
        SetCountText();
        if (SceneManager.GetActiveScene().name == "Level 1")
        {
            HighScoreManager.Instance.StartRun();
        }
    }



    void SetCountText()
    {
        countText.text = "Count: " + count.ToString() + "/" + totalCollectibles;
        if (count >= totalCollectibles)
        {
            winTextObject.SetActive(true);
            foreach (GameObject Enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Destroy(Enemy);
             }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            NextLevelButton.SetActive(true);
            ExitGameButton.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);

            audioSource.PlayOneShot(collectSound);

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
}