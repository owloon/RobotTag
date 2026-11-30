using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class PlayerController : MonoBehaviour
{
    public AudioClip collectSound;
    private AudioSource audioSource;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    private int count;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = 0;

        audioSource = GetComponent<AudioSource>();

        SetCountText();

        winTextObject.SetActive(false);
    }



    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= 7)
        {
            winTextObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            audioSource.PlayOneShot(collectSound);

            SetCountText();
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(GameObject.FindGameObjectWithTag("Player"));

            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }
}