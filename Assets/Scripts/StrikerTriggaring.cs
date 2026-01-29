using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrikerTriggaring : MonoBehaviour
{
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Striker"))
        {
            //Debug.Log("i am Triggaring");
            GameManager.instance.allOk = false;
            GameManager.instance.striker.GetComponent<SpriteRenderer>().color = Color.cyan;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Striker"))
        {
            //Debug.Log("i am exit Triggaring");
            GameManager.instance.allOk = true;
            GameManager.instance.striker.GetComponent<SpriteRenderer>().color = Color.blue;
        }
    }
}
