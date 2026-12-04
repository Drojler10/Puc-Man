using Unity.VisualScripting;
using UnityEngine;

public class Unky : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    [SerializeField] Transform BlunkyTransform;

    Rigidbody2D UnkyRB;



    void Start()
    {
        UnkyRB = GetComponent<Rigidbody2D>();
        //PucManTransform = FindAnyObjectByType<PucMan>().transform;
        BlunkyTransform = FindAnyObjectByType<Blunky>().transform;


    }

    private void Update()
    {


        Vector3 ghostPosition = UnkyRB.transform.position;
        Vector2 direction = BlunkyTransform.position - ghostPosition;
        transform.right = direction;


        UnkyRB.linearVelocity = (SpeedX * direction).normalized;
    }
}
