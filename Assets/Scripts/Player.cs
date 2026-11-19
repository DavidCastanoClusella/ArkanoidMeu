using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    public KeyCode left;
    public KeyCode right;
    public float velocityPlayer;

    public GameObject borderRight;
    public GameObject borderLeft;
    
    
    void Start()
    {
        
    }

    void Update()
    {

    }

    private void FixedUpdate()
    {
        movement();
    }

    private void movement()
    {
        if (Input.GetKey(left) && transform.position.x > borderLeft.transform.position.x)
        {
            transform.position += Vector3.left * velocityPlayer * Time.fixedDeltaTime;
        }
        if  (Input.GetKey(right)  && transform.position.x < borderRight.transform.position.x)
        {
            transform.position += Vector3.right * velocityPlayer * Time.fixedDeltaTime;
        }
    }

    
    
}
