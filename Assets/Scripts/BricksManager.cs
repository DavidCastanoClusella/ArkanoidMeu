using UnityEngine;

public class BricksManager : MonoBehaviour
{
    public GameObject brickPrefab;

    public  int Rows = 5;
    public  int Columns = 8;
    private const float Spacing = 0.1f;
    private const float BrickScale = 1.2f;
    private const float TopBorderY = 5.1f;
    private const float TopBorderHalfThickness = 0.2291f;
    private const float TopMargin = 0.1f;

    private void Start()
    {
        if (brickPrefab == null)
        {
            Debug.LogError("BricksManager needs a Brick prefab assigned.", this);
            return;
        }

        SpriteRenderer spriteRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("The Brick prefab needs a SpriteRenderer with a sprite to size the grid.", brickPrefab);
            return;
        }

        Vector2 brickSize = Vector2.Scale(
            spriteRenderer.sprite.bounds.size,
            new Vector2(brickPrefab.transform.lossyScale.x, brickPrefab.transform.lossyScale.y)) * BrickScale;
        float stepX = brickSize.x + Spacing;
        float stepY = brickSize.y + Spacing;
        float firstX = -(Columns - 1) * stepX * 0.5f;
        float firstY = TopBorderY - TopBorderHalfThickness - TopMargin - brickSize.y * 0.5f;

        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Vector3 position = new Vector3(
                    firstX + column * stepX,
                    firstY - row * stepY,
                    transform.position.z);
                GameObject brick = Instantiate(brickPrefab, position, Quaternion.identity, transform);
                brick.transform.localScale *= BrickScale;
            }
        }
    }
}
