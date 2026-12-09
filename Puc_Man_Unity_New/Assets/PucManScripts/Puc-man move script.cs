using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Pucmanmovescript : MonoBehaviour
{
    [SerializeField] float movespeed;
    [SerializeField] Rigidbody2D playerRB;
    [SerializeField] Vector2 movevector;

    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
    }
    public void Onmove(InputAction.CallbackContext context)
    {
        movevector = context.ReadValue<Vector2>();
        
        

    }


  
    
    private void FixedUpdate()
    {
        playerRB.linearVelocity = movevector * movespeed;
        Vector2 rotation = movevector;
        transform.right = rotation;


    }
}




