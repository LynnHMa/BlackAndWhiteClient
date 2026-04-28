using System;

namespace Assets.Scripts.Network.Packet.Server
{
    [Serializable]
    public class ServerAddToFindingPlayerQueuePacket : IServerPacket
    {
        public ServerAddToFindingPlayerQueuePacket()
        {
        }
        public void onReceive(){
            UIManager.Instance.uiEventMatchMaking();
        }
    }
}
