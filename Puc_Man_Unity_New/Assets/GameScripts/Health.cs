using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] bool IsPucMan;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {


        if(IsPucMan==true)
        {
            if (collision.gameObject.CompareTag("ghost"))
            {
                Destroy(gameObject);



            }


        }
     


    }
}
