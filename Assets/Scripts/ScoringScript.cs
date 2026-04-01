using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoringScript : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    int myScore = 0;
    // Update is called once per frame
    void Update()
    {
        scoreText.text = myScore.ToString();
        finalScoreText.text = "Final Score: "+myScore.ToString();
    }

    public void AddScore(int score)
    {
        myScore = myScore + score;
    }
}
