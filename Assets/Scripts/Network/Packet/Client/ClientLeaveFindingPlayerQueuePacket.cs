using System;
namespace Assets.Scripts.Network.Packet.Client
{
    [Serializable]
    public class ClientLeaveFindingPlayerQueuePacket : IClientPacket
    {
        public long uid { get; set; }
        public ClientLeaveFindingPlayerQueuePacket(long uid)
        {
            this.uid = uid;
        }
        public async void onReceive() { }
    }
}
