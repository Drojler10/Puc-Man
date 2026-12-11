using UnityEngine;
using System.Collections;

public class Punky : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    [SerializeField] Transform PunkyGoTowardsTransform;


    Rigidbody2D PunkyRB;



    void Start()
    {
        PunkyRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;



    }

    private void Update()
    {


        Vector3 ghostPosition = PunkyRB.transform.position;
        if(FindAnyObjectByType<GhostChecks>().RedirectPunky == true && FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == false)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            PunkyRB.linearVelocity = (SpeedX * 3 *  -direction).normalized;
            
        }
        else if(FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == true)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            PunkyRB.linearVelocity = (SpeedX * 3 * -direction).normalized;
        }
        else
        {
          
            Vector2 direction = PunkyGoTowardsTransform.position - ghostPosition;
            transform.right = direction;
            PunkyRB.linearVelocity = (SpeedX * 2 * direction).normalized;
        }


        transform.rotation = Quaternion.Euler(0, 0, 0);
       
    }
}
