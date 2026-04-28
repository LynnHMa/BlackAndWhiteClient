using System;
namespace Assets.Scripts.Network.Packet.Server
{
    [Serializable]
    public class ServerPlayerPutPiecePacket : IServerPacket
    {
        public Player player { get; set; }
        public int column { get; set; }
        public int row { get; set; }
        public ServerPlayerPutPiecePacket(Player player,int column,int row)
        {
            this.player = player;
            this.row = row;
            this.column = column;
        }
        public void onReceive(){
            var aimPoint = GameManager.Instance.getExistingPoint(column, row);
            GameManager.Instance.addPiece(player,aimPoint);
        }
    }
}
