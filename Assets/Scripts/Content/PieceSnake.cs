using Assets.Scripts.Utils;
using System.Collections.Generic;
using UnityEngine;

public class PieceSnake : MonoBehaviour
{
    private enum CheckingState
    {
        None,
        CheckingLeft,
        CheckingRight,
        Done
    }
    private EdgeCollider2D edgeCollider2D;
    private CheckingState checkingState = CheckingState.None;
    public Piece mainPiece;
    public HashSet<Piece> touchedPieces;
    public HashSet<Piece> validPieces;
    
    private void Awake()
    {
        edgeCollider2D = GetComponent<EdgeCollider2D>();
    }
    private void Update()
    {
        switch (checkingState)
        {
            case CheckingState.CheckingLeft:
                var leftP = edgeCollider2D.points[0];
                var newXLValue = leftP.x - getStepScake();

                edgeCollider2D.setPoint(0, new Vector2(newXLValue, 0));
                if (newXLValue <= getStepScake() * 4 - 0.1f) nextState();
                break;
            case CheckingState.CheckingRight:
                var rightP = edgeCollider2D.points[1];
                var newXRValue = rightP.x + getStepScake();
                edgeCollider2D.setPoint(1, new Vector2(newXRValue, 0));
                if (newXRValue >= getStepScake() * 4 - 0.1f) nextState();
                break;
            case CheckingState.Done:
                if (validPieces.Count >= 5 && GameManager.inGame)
                {
                    GameManager.Instance.gameOver(mainPiece.owner);
                }
                break;
        }
    }
    private float getStepScake()
    {
        return transform.rotation != Quaternion.identity ? 0.95f : 0.67f;
    }
    public void initSnake(Piece mainPiece)
    {
        this.mainPiece = mainPiece;
        touchedPieces = new HashSet<Piece>();
        validPieces = new HashSet<Piece>();
        touchedPieces.Add(mainPiece);
        validPieces.Add(mainPiece);

        checkingState = CheckingState.CheckingLeft;
        for (int i = 0; i < edgeCollider2D.pointCount; i++)
        {
            edgeCollider2D.points.SetValue(Vector2.zero, i);
        }
        Invoke("selfDestroy", GameManager.checkingTime);
    }
    private void nextState()
    {
        switch (checkingState)
        {
            case CheckingState.CheckingLeft:
                checkingState = CheckingState.CheckingRight;
                break;
            case CheckingState.CheckingRight:
                checkingState = CheckingState.Done;
                break;
        }
    }
    private void selfDestroy()
    {
        Destroy(transform.parent.gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (mainPiece == null || !GameManager.inGame) return;
        var piece = collision.GetComponent<Piece>();
        if (piece != null && piece.onBoard)
        {
            if (piece.chainedPoint == null || (piece.chainedPoint.line == mainPiece.chainedPoint.line && piece.chainedPoint.column == mainPiece.chainedPoint.column)) return;
            if (touchedPieces.Contains(piece)) return;
            if(piece.owner.uid != mainPiece.owner.uid)
            {
                nextState();
            }
            else
            {
                validPieces.Add(piece);
            }
            touchedPieces.Add(piece);
        }
    }
}
