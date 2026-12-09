using UnityEngine;

public class Pucmanpowerpellet : MonoBehaviour
{
    [SerializeField] bool issupersaiyan;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("powerpellet"))
        {
            issupersaiyan = true;


        }
        if (collision.gameObject.CompareTag("ghost"))
        {
            if (issupersaiyan == false)
            {
                Destroy(gameObject);


            }




        }
    }   }
