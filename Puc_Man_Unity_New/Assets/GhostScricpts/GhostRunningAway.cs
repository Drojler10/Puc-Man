using UnityEngine;


public class GhostRunningAway : MonoBehaviour
{
    [SerializeField] Animator ShiverMeTimber;

    public bool RunAwayNow;


    private void Update()
    {
        if(FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == true)
        {
            RunAwayNow = true;
            ShiverMeTimber.SetTrigger("Scarred");
            gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        }
        else
        {
            RunAwayNow = false;
            ShiverMeTimber.SetTrigger("HuntAgain");
            gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }
    }
}
