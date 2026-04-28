using System;
namespace Assets.Scripts.Network.Packet.Client
{
    [Serializable]
    public class ClientJoinFindingPlayerQueuePacket : IClientPacket
    {
        public Player player { get; set; }
        public ClientJoinFindingPlayerQueuePacket(Player player)
        {
            this.player = player;
        }
        public async void onReceive() { }
    }
}
