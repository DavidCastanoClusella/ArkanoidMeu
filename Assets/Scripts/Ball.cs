using UnityEngine;

public class Ball : MonoBehaviour
{
    public float force = 10.0f;

    private Vector2 pos;

    public KeyCode startAgaing;

    public GameObject text;

    private bool Res = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = this.transform.position;
        Invoke("moviment", 0);
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Res == true)
        {
           if (Input.GetKey(startAgaing))
           {
               Invoke("moviment", 0);
               text.SetActive(false);
               Res = false;
           } 
        }
        
    }

    public void moviment()
    {
        Rigidbody2D r = GetComponent<Rigidbody2D>();
        
        
        Vector3 rand = Random.insideUnitCircle.normalized;

        
        r.AddForce(rand * force);
    }

    public void reset()
    {
        text.SetActive(true);
        Transform t = this.GetComponent<Transform>();
        t.position = pos;
        Rigidbody2D r1 = this.GetComponent<Rigidbody2D>();
        r1.linearVelocity = Vector2.zero;
        Res = true;

    }
}
