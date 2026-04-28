using System;
using UnityEngine;

[Serializable]
public class Piece : MonoBehaviour
{
    public Player owner { get; set; }
    public Point chainedPoint { get; set; }
    public bool onBoard { get; set; } = false;
    private void Update()
    {
        updateColor();
    }
    private void updateColor()
    {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            return;
        }
        if (owner == null)
        {
            spriteRenderer.color = Color.white;
            return;
        }
        switch (owner.color)
        {
            case PlayerColor.White:
                spriteRenderer.color = Color.white;
                break;
            case PlayerColor.Black:
                spriteRenderer.color = Color.black;
                break;
            case PlayerColor.None:
                spriteRenderer.color = Color.red;
                break;
        }
    }

    private void OnTriggerStay2D(UnityEngine.Collider2D collision)
    {
        var point = collision.gameObject.GetComponent<Point>();
        if (point != null && point.piece == null)
        {
            chainedPoint = point;
        }
    }
    private void OnTriggerExit2D(UnityEngine.Collider2D collision)
    {
        var point = collision.gameObject.GetComponent<Point>();
        if (point != null)
        {
            chainedPoint = null;
        }
    }
}
