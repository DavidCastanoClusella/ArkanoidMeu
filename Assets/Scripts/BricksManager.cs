using UnityEngine;

public class BricksManager : MonoBehaviour
{
    public GameObject brickPrefab;

    // files i columnes del primer nivell, a cada nivell en surten mes
    public  int Rows = 4;
    public  int Columns = 7;
    public int MaxRows = 7;
    public int MaxColumns = 11;

    private const float Spacing = 0.1f;
    private const float BrickScale = 1.2f;
    private const float TopBorderY = 5.1f;
    private const float TopBorderHalfThickness = 0.2291f;
    private const float TopMargin = 0.1f;

    // Crea els bricks del nivell i retorna quants n'hi ha
    public int CreateLevel(int level)
    {
        if (brickPrefab == null)
        {
            Debug.LogError("BricksManager needs a Brick prefab assigned.", this);
            return 0;
        }

        SpriteRenderer spriteRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("The Brick prefab needs a SpriteRenderer with a sprite to size the grid.", brickPrefab);
            return 0;
        }

        // esborrem el que quedi del nivell anterior
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        int rows = Mathf.Min(Rows + level - 1, MaxRows);
        int columns = Mathf.Min(Columns + level - 1, MaxColumns);

        // probabilitat de bricks resistents segons el nivell
        float chance2 = Mathf.Min(0.15f + 0.08f * (level - 1), 0.4f);
        float chance3 = Mathf.Min(0.07f * (level - 1), 0.35f);

        Vector2 brickSize = Vector2.Scale(
            spriteRenderer.sprite.bounds.size,
            new Vector2(brickPrefab.transform.lossyScale.x, brickPrefab.transform.lossyScale.y)) * BrickScale;
        float stepX = brickSize.x + Spacing;
        float stepY = brickSize.y + Spacing;
        float firstX = -(columns - 1) * stepX * 0.5f;
        float firstY = TopBorderY - TopBorderHalfThickness - TopMargin - brickSize.y * 0.5f;

        int count = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = new Vector3(
                    firstX + column * stepX,
                    firstY - row * stepY,
                    transform.position.z);
                GameObject brick = Instantiate(brickPrefab, position, Quaternion.identity, transform);
                brick.transform.localScale *= BrickScale;

                int resistance = 1;
                float r = Random.value;
                if (r < chance3)
                {
                    resistance = 3;
                }
                else if (r < chance3 + chance2)
                {
                    resistance = 2;
                }
                brick.GetComponent<Brick>().Setup(resistance);
                count++;
            }
        }

        return count;
    }

    public void SetPiercing(bool piercing)
    {
        foreach (Brick b in GetComponentsInChildren<Brick>())
        {
            b.SetPiercing(piercing);
        }
    }
}
