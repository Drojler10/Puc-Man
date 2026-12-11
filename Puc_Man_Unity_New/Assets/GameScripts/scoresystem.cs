using TMPro;
using UnityEngine;

public class scoresystem : MonoBehaviour
{
    [SerializeField] int totalscore;

    [SerializeField] TextMeshProUGUI scorekeeper;

    public void Getscore(int score)
    {
        totalscore += score;

        scorekeeper.text = totalscore.ToString();


}  }
