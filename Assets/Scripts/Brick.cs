using System;
using Unity.VisualScripting;
using UnityEngine;

public class Brick : MonoBehaviour
{

    private GameManager gm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Ball")
        {
            Destroy(gameObject);
            
            gm.AddDestroyedBrick();
            
            gm.AddScore();
        }
    }
}
