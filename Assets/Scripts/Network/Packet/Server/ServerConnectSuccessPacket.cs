using System;
namespace Assets.Scripts.Network.Packet.Server
{
    [Serializable]
    public class ServerConnectSuccessPacket : IServerPacket
    {
        public long playerUid { get; set; }
        public ServerConnectSuccessPacket(long playerUid)
        {
            this.playerUid = playerUid;
        }
        public void onReceive(){
            UnityEngine.Debug.Log("[Client] Welcome to this server!Your temporary uid is: " + playerUid);
            GameApp.currentPlayer.uid = playerUid;
        }
    }
}
