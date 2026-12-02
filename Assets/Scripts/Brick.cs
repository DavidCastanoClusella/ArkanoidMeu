using System;
using UnityEngine;

public class Brick : MonoBehaviour
{
    // impactes que necessita per trencar-se
    public int resistance = 1;

    private GameManager gm;
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private SpriteRenderer crack;

    private int hits = 0;
    private bool broken = false;

    // colors segons la resistencia
    private static readonly Color normalColor = new Color(1f, 0f, 0f);
    private static readonly Color strongColor = new Color(1f, 0.55f, 0f);
    private static readonly Color hardColor = new Color(0.75f, 0.75f, 0.8f);

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        SetPiercing(gm.IsPiercing());
        UpdateLook();
    }

    public void Setup(int res)
    {
        resistance = res;
        hits = 0;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Hit();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // pilota perforant: el brick es trenca directament
        if (other.gameObject.GetComponent<Ball>() != null)
        {
            Break();
        }
    }

    private void Hit()
    {
        if (broken)
        {
            return;
        }

        hits++;
        if (hits >= resistance)
        {
            Break();
        }
        else
        {
            gm.BrickDamaged();
            SoundManager.Play("brickHit");
            UpdateLook();
        }
    }

    private void Break()
    {
        if (broken)
        {
            return;
        }
        broken = true;

        SoundManager.Play("brickBreak");
        gm.BrickDestroyed(transform.position, resistance);
        Destroy(gameObject);
    }

    public void SetPiercing(bool piercing)
    {
        col.isTrigger = piercing;
    }

    private void UpdateLook()
    {
        Color baseColor = normalColor;
        if (resistance == 2)
        {
            baseColor = strongColor;
        }
        else if (resistance >= 3)
        {
            baseColor = hardColor;
        }

        // com mes cops rep, mes fosc
        float damage = (float)hits / resistance;
        sr.color = Color.Lerp(baseColor, Color.black, damage * 0.5f);

        if (hits > 0)
        {
            ShowCrack();
        }
    }

    private void ShowCrack()
    {
        string spriteName = hits == 1 ? "Crack1" : "Crack2";
        Sprite crackSprite = LoadSprite("Sprites/" + spriteName);
        if (crackSprite == null)
        {
            return;
        }

        if (crack == null)
        {
            GameObject c = new GameObject("Crack");
            c.transform.SetParent(transform, false);
            crack = c.AddComponent<SpriteRenderer>();
            crack.sortingOrder = sr.sortingOrder + 1;
        }

        crack.sprite = crackSprite;

        // que l'esquerda ocupi tot el brick
        Vector2 brickSize = sr.sprite.bounds.size;
        Vector2 crackSize = crackSprite.bounds.size;
        crack.transform.localScale = new Vector3(brickSize.x / crackSize.x, brickSize.y / crackSize.y, 1);
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite s = Resources.Load<Sprite>(path);
        if (s == null)
        {
            // per si la imatge no s'ha importat com a sprite
            Texture2D tex = Resources.Load<Texture2D>(path);
            if (tex != null)
            {
                s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100);
            }
        }
        return s;
    }
}
