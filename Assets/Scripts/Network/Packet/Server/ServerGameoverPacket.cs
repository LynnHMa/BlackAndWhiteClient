using System;
namespace Assets.Scripts.Network.Packet.Server
{
    [Serializable]
    public class ServerGameoverPacket : IServerPacket
    {
        public Player winner { get; set; }
        public ServerGameoverPacket(Player winner)
        {
            this.winner = winner;
        }
        public void onReceive(){}
    }
}
