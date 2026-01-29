using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StrikerCtrl : MonoBehaviour
{
    [SerializeField] Vector2 homeLine;
    [SerializeField] Slider slider;
    [SerializeField] LayerMask layermask;
    [SerializeField] LineRenderer aim;
    Vector3 pos;
    Vector3 worldMousePos;
    Vector3 dir;
    float draw;
    float drawThrashold = 0.15f;
    float mag;
    float magThrashold = 0.0025f;
    float power = 800f; //300f
    bool canAim;
    Rigidbody2D rb;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pos = transform.position;
        slider.minValue = -homeLine.x;
        slider.maxValue = homeLine.x;
        slider.value = 0;
        slider.onValueChanged.AddListener(Reorient);
    }

    public void Reorient(float posX)
    {
        ResetForces();
        pos.x = posX;
        transform.position = pos;
    }
    public void ResetForces()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity=0;
        foreach (GameObject coin in GameManager.instance.coins)
        {
            coin.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldMousePos.z = pos.z;
        mag = rb.velocity.sqrMagnitude;

        if (mag == 0)
        {
            if (Input.GetMouseButtonDown(0) && GameManager.instance.allOk)
            {

                if (Physics2D.Raycast(worldMousePos, Vector2.zero, 20f, layermask))
                {
                    canAim = aim.enabled = true;
                }
            }
            if (Input.GetMouseButton(0))
            {
                if (canAim)
                {
                    dir = (pos - worldMousePos).normalized;
                    draw = Vector3.Distance(pos, worldMousePos);
                    aim.SetPosition(0, pos);
                    aim.SetPosition(1, pos + dir * draw);
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (canAim)
                {
                    foreach(GameObject coin in GameManager.instance.coins)
                    {
                        coin.gameObject.GetComponent<CircleCollider2D>().isTrigger = false;
                    }
                    if (draw > drawThrashold)
                    {
                        if(draw > 3.5f)
                        {
                            draw = 3.5f;
                        }
                        Debug.Log("draw : " + draw);
                        rb.AddForce(dir * draw * power);
                        canAim = aim.enabled = false;
                        draw = 0;
                        slider.interactable = false;
                    }

                }
            }
        }
        if(mag>0 && mag < magThrashold)
        {
            Reorient(slider.value);
            slider.interactable = true;
        }
    }
}
