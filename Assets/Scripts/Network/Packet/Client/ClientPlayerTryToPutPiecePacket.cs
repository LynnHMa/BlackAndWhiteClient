using System;
namespace Assets.Scripts.Network.Packet.Client
{
    [Serializable]
    public class ClientPlayerTryToPutPiecePacket : IClientPacket
    {
        public long uid { get; set; }
        public int column { get; set; } 
        public int row { get; set; }
        public ClientPlayerTryToPutPiecePacket(long uid, int column, int row)
        {
            this.uid = uid;
            this.column = column;
            this.row = row;
        }
        public async void onReceive() { }
    }
}
