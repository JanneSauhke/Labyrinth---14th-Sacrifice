using TMPro;
using UnityEngine;

public class HighScore : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI score;
    int cLevel;
    int cScore;
    int highScore;
    void Start()
    {
        cLevel = PlayerPrefs.GetInt("cLevel");
        cScore = PlayerPrefs.GetInt("pScore");
        highScore = PlayerPrefs.GetInt("hScore");
        ShowScore();
    }
    public void ShowScore()
    {
        score.text = $"{"Current level: "}{cLevel}{"\nScore: "}{cScore}{"\nHigh Score: "}{highScore}";
    }
}
