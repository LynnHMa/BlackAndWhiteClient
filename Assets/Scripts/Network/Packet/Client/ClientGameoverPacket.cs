using System;
namespace Assets.Scripts.Network.Packet.Client
{
    [Serializable]
    public class ClientGameoverPacket : IClientPacket
    {
        public long uid { get; set; }
        public Player winner { get; set; }
        public ClientGameoverPacket(long uid,Player winner)
        {
            this.uid = uid;
            this.winner = winner;
        }
        public async void onReceive() { }
    }
}
