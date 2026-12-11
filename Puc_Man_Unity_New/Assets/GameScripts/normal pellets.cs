using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class normalpellets : MonoBehaviour
{
    [SerializeField] scoresystem score;
    [SerializeField] int scoreamount;

    private void Start()
    {
        score = FindAnyObjectByType<scoresystem>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {



        if (collision.gameObject.CompareTag("Player"))
        {


            Destroy(gameObject);
            score.Getscore(scoreamount);






        }
    }
}
