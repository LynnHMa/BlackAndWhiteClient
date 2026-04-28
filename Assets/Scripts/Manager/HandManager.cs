using Assets.Scripts.Network;
using Assets.Scripts.Network.Packet.Client;
using System.Threading.Tasks;
using UnityEngine;

public class HandManager : GameApp
{
    public static HandManager Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }
    public bool holdingPiece { get; set; }
    public Piece currentPiece { get; set; }
    private async void Update()
    {
        if (holdingPiece)
        {
            updatePiecePos();
            if (Input.GetMouseButtonDown(0))
            {
                await tryToPutPiece();
            }
        }
    }
    private async Task<bool> tryToPutPiece()
    {
        if (currentPiece != null && currentPiece.chainedPoint != null)
        {
            await GameClient.sendPacketAsync(new ClientPlayerTryToPutPiecePacket(currentPlayer.uid,currentPiece.chainedPoint.column,currentPiece.chainedPoint.line));

            Destroy(currentPiece.gameObject);
            currentPiece = null;
            holdingPiece = false;

            return true;
        }
        else return false;
    }
    private void updatePiecePos()
    {
        if(currentPiece != null)
        {
            currentPiece.transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition) + new Vector3(0, 0, 10);
        }
    }
}
