using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI timerText;

    private void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (HighScoreManager.Instance != null)
        {
            timerText.text = HighScoreManager.FormatTime(
                HighScoreManager.Instance.elapsedTime);
        }
    }
}
