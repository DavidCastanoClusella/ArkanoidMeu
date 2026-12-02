using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    public KeyCode left;
    public KeyCode right;
    public float velocityPlayer;

    public GameObject borderRight;
    public GameObject borderLeft;

    public float wideMultiplier = 1.5f;

    private Vector3 originalScale;
    private int direction = 0;

    void Start()
    {
        originalScale = transform.localScale;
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
        direction = 0;

        float halfWidth = transform.localScale.x * 0.5f;
        float borderHalf = borderLeft.transform.localScale.y * 0.5f;
        float minX = borderLeft.transform.position.x + borderHalf + halfWidth;
        float maxX = borderRight.transform.position.x - borderHalf - halfWidth;

        if (Input.GetKey(left) && transform.position.x > minX)
        {
            transform.position += Vector3.left * velocityPlayer * Time.fixedDeltaTime;
            direction = -1;
        }
        if (Input.GetKey(right) && transform.position.x < maxX)
        {
            transform.position += Vector3.right * velocityPlayer * Time.fixedDeltaTime;
            direction = 1;
        }

        // que no se surti de les parets (per exemple quan s'amplia)
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    public int GetDirection()
    {
        return direction;
    }

    public void SetWide(bool wide)
    {
        if (wide)
        {
            transform.localScale = new Vector3(originalScale.x * wideMultiplier, originalScale.y, originalScale.z);
        }
        else
        {
            transform.localScale = originalScale;
        }
    }
}
