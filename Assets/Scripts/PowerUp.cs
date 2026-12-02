using TMPro;
using UnityEngine;

public enum PowerUpType
{
    MultiBall,
    ExtraLife,
    WidePaddle,
    PiercingBall
}

public class PowerUp : MonoBehaviour
{
    public PowerUpType type;
    public float fallSpeed = 2.5f;

    // per sota d'aquesta altura ja ha sortit del camp
    private const float BottomLimit = -5.5f;

    private GameManager gm;

    void Start()
    {
        gm = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
    }

    void Update()
    {

        // ha caigut fora: desapareix sense fer res
        if (transform.position.y < BottomLimit)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.GetComponent<Player>() != null)
        {
            gm.CollectPowerUp(type);
            Destroy(gameObject);
        }
    }

    // Crea el power-up (una capsula de color amb una lletra)
    public static PowerUp Create(PowerUpType type, Vector3 position, Sprite sprite)
    {
        GameObject go = new GameObject("PowerUp_" + type);
        go.transform.position = position;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.7f, 0.35f);

        GameObject body = new GameObject("Body");
        body.transform.SetParent(go.transform, false);
        body.transform.localScale = new Vector3(0.7f, 0.35f, 1);
        SpriteRenderer sr = body.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = GetColor(type);
        sr.sortingOrder = 2;

        GameObject letter = new GameObject("Letter");
        letter.transform.SetParent(go.transform, false);
        TextMeshPro text = letter.AddComponent<TextMeshPro>();
        text.text = GetLetter(type);
        text.fontSize = 3;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.black;
        text.rectTransform.sizeDelta = new Vector2(0.7f, 0.35f);
        text.sortingOrder = 3;

        PowerUp p = go.AddComponent<PowerUp>();
        p.type = type;
        return p;
    }

    private static Color GetColor(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MultiBall: return new Color(0.3f, 0.9f, 1f);
            case PowerUpType.ExtraLife: return new Color(0.2f, 1f, 0.2f);
            case PowerUpType.WidePaddle: return new Color(1f, 0.9f, 0.2f);
            default: return new Color(1f, 0.3f, 1f);
        }
    }

    private static string GetLetter(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MultiBall: return "M";
            case PowerUpType.ExtraLife: return "+1";
            case PowerUpType.WidePaddle: return "W";
            default: return "P";
        }
    }
}
