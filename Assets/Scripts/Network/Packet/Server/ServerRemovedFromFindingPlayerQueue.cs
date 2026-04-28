using System;
namespace BlackAndWhiteServer.Network.Packet.Server
{
    [Serializable]
    public class ServerRemovedFromFindingPlayerQueue : IServerPacket
    {
        public ServerRemovedFromFindingPlayerQueue()
        {
        }
        public void onReceive(){
            UIManager.Instance.uiEventCancelMatchmaking();
        }
    }
}
