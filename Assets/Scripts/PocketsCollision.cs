using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PocketsCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coins"))
        {
            collision.gameObject.SetActive(false);
        }
    }
}
