using UnityEngine;
using System.Collections.Generic;

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance;

    public float elapsedTime = 0f;
    public bool timerRunning = false;

    private List<float> highScores = new List<float>();
    private const int MaxScores = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null)
            {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadScores();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    public void StartRun()
    {
        elapsedTime = 0f;
        timerRunning = true;
    }

    public void FinishRun()
    {
        if (!timerRunning)
            return;
        timerRunning = false;
        highScores.Add(elapsedTime);
        highScores.Sort();

        if (highScores.Count > MaxScores)
        {
            highScores.RemoveAt(highScores.Count - 1);
        }
        SaveScores();
    }
    private void SaveScores()
    {
        PlayerPrefs.SetInt("ScoreCount", highScores.Count);

        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetFloat("Score_" + i, highScores[i]);
        }

        PlayerPrefs.Save();
    }
    private void LoadScores()
    {
        highScores.Clear();
        int count = PlayerPrefs.GetInt("Scorecount", 0);
        for (int i = 0; i < count; i++)
        {
            highScores.Add(PlayerPrefs.GetFloat("Score_" + i));
        }
        highScores.Sort();
    }
    public string GetHighScores()
    {
        string result = "";

        for (int i = 0; i < highScores.Count; i++)
        {
            result += (i + 1) + ". " +
                FormatTime(highScores[i]) + "\n";
        }

        return result;
    }
    public static string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        int milliseconds = Mathf.FloorToInt((time % 1) * 100);

        return $"{minutes:00}:{seconds:00}.{milliseconds:00}";
    }
}
