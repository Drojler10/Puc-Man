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
        }
        else
        {
            RunAwayNow = false;
            ShiverMeTimber.SetTrigger("HuntAgain");
        }
    }
}
