using Unity.VisualScripting;
using UnityEngine;

public class Chlamydia : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    
    

    Rigidbody2D ChlamydiaRB;

    [Header("GoFromPlayer")]
   
    float GoAwayTimer;
    [SerializeField] float GoAwayTime;

   



    void Start()
    {
        ChlamydiaRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;
        


    }

    private void Update()
    {
        Vector3 ghostPosition = ChlamydiaRB.transform.position;

        if (GoAwayTimer >= 0 && FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == false)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            ChlamydiaRB.linearVelocity = (SpeedX * 2 * -direction).normalized;
        }
        else if (FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == true)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            ChlamydiaRB.linearVelocity = (SpeedX * 3 * -direction).normalized;
        }
        else
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            ChlamydiaRB.linearVelocity = (SpeedX * direction).normalized;
        }

      

        if(FindAnyObjectByType<GhostChecks>().GoAwayChlamydia == true)
        {
            GoAwayTimer = GoAwayTime;
           
        }

        GoAwayTimer -= Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
