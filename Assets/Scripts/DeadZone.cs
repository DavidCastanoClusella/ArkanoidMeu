using System;
using UnityEngine;

public class DeadZone : MonoBehaviour
{
    public GameObject gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Ball")
        {
            other.gameObject.GetComponent<Ball>().reset();
            gameManager.GetComponent<GameManager>().LoseLife();
        };
    }
}
