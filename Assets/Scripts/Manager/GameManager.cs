using System.Collections.Generic;
using UnityEngine;
using System;

public class GameManager : GameApp
{
    public static GameManager Instance { get; private set; }
    public static GameObject chessboard;
    public static HashSet<Piece> pieceList;
    public static HashSet<Point> pointList;
    public static Player self;
    public static Player enemy;
    public static Player currentTurnPlayer;
    public static float checkingTime = 1f;
    public static bool inGame;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        //initGame(new Player("test1", 100, PlayerColor.Black), new Player("test2", 200, PlayerColor.White));
    }
    public void initChessboard()
    {
        try
        {
            pieceList = new HashSet<Piece>();
            pointList = new HashSet<Point>();
            chessboard = Instantiate(prefabManager.chessboardPrefab);
            var cellScale = 0.67f;
            for (int line = -7; line < 9; line++)
            {
                for (int column = -7; column < 9; column++)
                {
                    var point = Instantiate(prefabManager.pointPrefab, new Vector3(-cellScale * column + cellScale / 2, -cellScale * line + cellScale / 2, 0), Quaternion.identity);
                    point.line = line + 9;
                    point.column = 7 - column;
                    point.name = "Point_L" + point.line + "_C" + point.column;
                    point.transform.SetParent(chessboard?.transform.GetChild(1));
                    pointList.Add(point);
                }
            }
        }
        catch(Exception ex)
        {
            print("部署棋盘时出现错误！" + ex.Message);
            print(ex.StackTrace);
        }
    }


    public void initGame(Player self,Player enemy)
    {
        try
        {
            GameManager.self = self;
            GameManager.enemy = enemy;
            initChessboard();
            uiManager.uiEventGameStart();
            uiManager.uiEventCancelMatchmaking();
            uiManager.openMsgBox("Game Start!\nYour color is " + self.color.ToString());
            inGame = true;
            if (self.color == PlayerColor.Black) onYourTurn();
        }
        catch (Exception ex)
        {
            print("初始化游戏时出现错误！" + ex.Message);
            print(ex.StackTrace);
        }
    }

    public void gameOver(Player winner)
    {
        inGame = false;
        self = null;
        enemy = null;
        uiManager.openMsgBox("Game Over! \nWinner: " + winner.playerName,() =>
        {
            Destroy(chessboard);
            uiManager.uiEventBackToMenu();
        });
    }

    public void addPiece(Player owner,Point point)
    {
        if (point.piece != null) return;
        var piece = Instantiate(PrefabManager.Instance.piecePrefab);
        piece.owner = owner;
        piece.chainedPoint = point;
        point.piece = piece;
        piece.transform.position = point.transform.position;
        piece.onBoard = true;
        piece.transform.SetParent(chessboard?.transform);
        pieceList.Add(piece);
        checkGameEnd();
    }

    public void checkGameEnd()
    {
        foreach (var piece in pieceList)
        {
            var checkingSnakesGroup = Instantiate(prefabManager.pieceSnakesGroupPrefab, piece.transform.position, Quaternion.identity);
            foreach (var snake in checkingSnakesGroup.GetComponentsInChildren<PieceSnake>())
            {
                if (snake != null) {
                    snake.initSnake(piece);
                }
            }
        }
        Invoke("nextTurn", checkingTime);
    }

    public void onYourTurn()
    {
        if (!inGame) return;
        handManager.currentPiece = Instantiate(prefabManager.piecePrefab);
        handManager.currentPiece.transform.SetParent(chessboard?.transform);
        handManager.currentPiece.owner = self;
        handManager.holdingPiece = true;
        currentTurnPlayer = self;
    }
    public void onEnemyTurn()
    {
        handManager.holdingPiece = false;
        currentTurnPlayer = enemy;
    }
    public void nextTurn()
    {
        if (currentTurnPlayer == self)
        {
            onEnemyTurn();
        }
        else onYourTurn();
    }
    public Point getExistingPoint(int column,int row)
    {
        foreach (var point in pointList)
        {
            if (point.column == column && point.line == row) return point;
        }
        return null;
    }
}
