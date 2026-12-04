using UnityEngine;

public class Chlamydia : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    
    [SerializeField] public bool GoAway;

    Rigidbody2D ChlamydiaRB;



    void Start()
    {
        ChlamydiaRB = GetComponent<Rigidbody2D>();
        PucManTransform = FindAnyObjectByType<Pucmanmovescript>().transform;
        


    }

    private void Update()
    {
        Vector3 ghostPosition = ChlamydiaRB.transform.position;

        if (GoAway == true)
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            ChlamydiaRB.linearVelocity = (SpeedX * -direction).normalized;
        }
        else
        {
            Vector2 direction = PucManTransform.position - ghostPosition;
            transform.right = direction;
            ChlamydiaRB.linearVelocity = (SpeedX * direction).normalized;
        }





    }
}
