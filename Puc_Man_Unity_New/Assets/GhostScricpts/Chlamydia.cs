using Unity.VisualScripting;
using UnityEngine;

public class Chlamydia : MonoBehaviour
{
    [SerializeField] float SpeedX;
    [SerializeField] Transform PucManTransform;
    
    

    Rigidbody2D ChlamydiaRB;

    [Header("GoFromPlayer")]
    [SerializeField] Transform PucManCheckTransform;
    [SerializeField] float CheckArea;
    [SerializeField] LayerMask PucManLayer;
    [SerializeField] bool GoAway;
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

        if (GoAwayTimer >= 0)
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

        GoAway = Physics2D.OverlapCircle(PucManCheckTransform.position, CheckArea, PucManLayer);

        if(GoAway == true)
        {
            GoAwayTimer = GoAwayTime;
           
        }

        GoAwayTimer -= Time.deltaTime;
    }
}
