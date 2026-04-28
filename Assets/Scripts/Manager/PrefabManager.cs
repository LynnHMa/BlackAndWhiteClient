using UnityEngine;

public class PrefabManager : GameApp
{
    public static PrefabManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    [Header("Game")]
    public GameObject chessboardPrefab;
    public Point pointPrefab;
    public Piece piecePrefab;
    public GameObject pieceSnakesGroupPrefab;
}
