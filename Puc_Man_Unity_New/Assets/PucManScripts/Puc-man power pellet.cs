using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pucmanpowerpellet : MonoBehaviour
{
    [SerializeField] public bool issupersaiyan;
    private Coroutine supersaiyancoriutine;
    [SerializeField] float powerpelletboostduration = 5f;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("powerpellet"))
        {
            issupersaiyan = true;
            if (supersaiyancoriutine != null)
            {
                StopCoroutine(supersaiyancoriutine);
            }
            supersaiyancoriutine = StartCoroutine(Resetpowerpellet());
        }
        if (collision.gameObject.CompareTag("ghost"))
        {
            if (issupersaiyan == false)
            {
                Destroy(gameObject);


            }




 
        
        }
    }

 

    public IEnumerator Resetpowerpellet()
    {
        yield return new WaitForSeconds(powerpelletboostduration);

        issupersaiyan = false;

      supersaiyancoriutine = null;


    }





}

