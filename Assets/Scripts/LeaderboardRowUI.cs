// LeaderboardRowUI.cs
using TMPro;
using UnityEngine;

public class LeaderboardRowUI : MonoBehaviour
{
    public TMP_Text rankText;
    public TMP_Text nameText;
    public TMP_Text scoreText;

    public void Set(int rank, string name, int score)
    {
        if (rankText)  rankText.text  = rank.ToString();
        if (nameText)  nameText.text  = name;
        if (scoreText) scoreText.text = score.ToString();
    }
}
