using UnityEngine;

public class Punky : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;


    Rigidbody2D PunkyRB;



    void Start()
    {
        PunkyRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;



    }

    private void Update()
    {


        Vector3 ghostPosition = PunkyRB.transform.position;
        Vector2 direction = PucManTransform.position - ghostPosition;
        transform.right = direction;


        PunkyRB.linearVelocity = (SpeedX * direction).normalized;
    }
}
