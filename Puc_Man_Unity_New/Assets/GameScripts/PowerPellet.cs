using UnityEngine;

public class PowerPellet : MonoBehaviour
{
    [SerializeField] bool issupersaiyan;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("powerpellet"))
        {
            issupersaiyan = true;


        }
        
        
            if (collision.gameObject.CompareTag("Player"))
            {
              if(issupersaiyan==false)
            {
                Destroy(gameObject);


            }
               



            }
    }
}
