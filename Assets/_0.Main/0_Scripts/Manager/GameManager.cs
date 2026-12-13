using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : ScriptLibrary.Singletons.Singleton<GameManager>
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI scoreText2;

    [SerializeField] private GameObject gameOverScreen;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void StartGame()
    {
        
    }
    public void EndGame()
    {

        Time.timeScale = 0f;
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (RhythmHandler.Instance != null)
        {
            RhythmHandler.Instance.SetMusicPaused(true);
        }

        gameOverScreen.SetActive(true);
    }
    
    public void UpdateScore(string score)
    {
        scoreText.text = score;
        StartCoroutine(LerpTextAlpha(scoreText, 1f, 0f, 1f));
    }

    int currentScore = 0;
    public void UpdateScore2(int score)
    {
        currentScore += score;
        scoreText2.text = currentScore.ToString();
    }
    private IEnumerator LerpTextAlpha(TextMeshProUGUI text, float startAlpha, float endAlpha, float duration)
    {
        float elapsedTime = 0f;
        Color originalColor = text.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, endAlpha);
    }
}
