using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject striker;
    public List<GameObject> coins;
    public bool allOk = true;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        /*foreach(GameObject coin in coins)
        {
            coin.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
        }*/
    }
   
}
