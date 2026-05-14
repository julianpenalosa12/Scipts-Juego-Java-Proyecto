using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUILv4 : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    void Update()
    {
        scoreText.text = "Puntos: " + GameManager.Instance.score;
    }
}
