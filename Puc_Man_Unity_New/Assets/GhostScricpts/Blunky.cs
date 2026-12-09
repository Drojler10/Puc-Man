using UnityEngine;

public class Blunky : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
 

    Rigidbody2D BlunkyRB;



    void Start()
    {
        BlunkyRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;
        


    }

    private void Update()
    {


        Vector3 ghostPosition = BlunkyRB.transform.position;
        Vector2 direction = PucManTransform.position - ghostPosition;
        transform.right = direction;


        BlunkyRB.linearVelocity = (SpeedX * direction).normalized;

        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
