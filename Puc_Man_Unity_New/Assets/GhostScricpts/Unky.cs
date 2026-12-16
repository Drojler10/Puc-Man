using Unity.VisualScripting;
using UnityEngine;

public class Unky : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    [SerializeField] Transform BlunkyTransform;
    [SerializeField] public bool FindANewWay;

    Rigidbody2D UnkyRB;



    void Start()
    {
        UnkyRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;
        BlunkyTransform = FindAnyObjectByType<Blunky>().transform;


    }

    private void Update()
    {
        Vector3 ghostPosition = UnkyRB.transform.position;

       
        if(FindAnyObjectByType<GhostChecks>().FindANewWayUnky == true && FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == false)
        {
            Vector2 direction1 = PucManTransform.position - ghostPosition;
            Vector2 direction2 = BlunkyTransform.position - ghostPosition;
            transform.right = direction1;
            transform.right = direction2;
            UnkyRB.linearVelocity =  (SpeedX * 2 * -direction2 + SpeedX * 3 *  direction1).normalized;

            
           
        }
        else if (FindAnyObjectByType<Pucmanpowerpellet>().issupersaiyan == true)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            UnkyRB.linearVelocity = (SpeedX * 3 * -direction).normalized;
        }
        else
        {
            Vector2 direction = BlunkyTransform.position - ghostPosition;
            transform.right = direction;
            UnkyRB.linearVelocity = (SpeedX * direction).normalized;
        }



        transform.rotation = Quaternion.Euler(0, 0, 0);

    }
}
