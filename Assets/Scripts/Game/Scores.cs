using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BestScoreData
{
    public int score=0;
}
public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public Text scoreText;// Sebelumnya: socreText

    private bool newBestScore = false;
    private BestScoreData bestScores_ = new BestScoreData();
    private int currentScores_;

    private string bestScoreKey_ = "bsdat";

    private void Awake()
    {
        if (BinaryDataStream.Exist(bestScoreKey_))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    private IEnumerator ReadDataFile()
    {
        bestScores_ = BinaryDataStream.Read<BestScoreData>(bestScoreKey_);
        yield return new WaitForEndOfFrame();
        GameEvents.UpdateBestScoreBar(currentScores_, bestScores_.score);
    }



    void Start()
    {
        currentScores_ = 0;
        newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText();
    }

    private void OnEnable()
    {
        GameEvents.AddScores += AddScores;
        GameEvents.GameOver += SaveBestScores;
    }

    private void OnDisable()
    {
        GameEvents.AddScores -= AddScores;
        GameEvents.GameOver -= SaveBestScores;
    }

    public void SaveBestScores(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScores_,bestScoreKey_);
    }

    private void AddScores(int scores) // Sebelumnya: socres
    {
        currentScores_ += scores;
        if (currentScores_ > bestScores_.score)
        {
            newBestScore = true;
            bestScores_.score = currentScores_;
            SaveBestScores(true);
        }
        GameEvents.UpdateBestScoreBar(currentScores_, bestScores_.score);
        UpdateScoreText();
        UpdateSquareColor();
    }
    private void UpdateSquareColor()
    {
        if (GameEvents.UpdateSquareColor != null && currentScores_ >= squareTextureData.tresholdVal)
        {
            squareTextureData.UpdateColors(currentScores_); 
            GameEvents.UpdateSquareColor(squareTextureData.currentColor);
        }

    }

    private void UpdateScoreText()
    {
        scoreText.text = currentScores_.ToString();
    }
}
