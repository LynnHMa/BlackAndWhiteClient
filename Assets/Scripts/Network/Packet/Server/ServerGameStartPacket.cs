using System;
namespace Assets.Scripts.Network.Packet.Server
{
    [Serializable]
    public class ServerGameStartPacket : IServerPacket
    {
        public Player player1 { get; set; }
        public Player player2 { get; set; }
        public ServerGameStartPacket(Player player1,Player player2)
        {
            this.player1 = player1;
            this.player2 = player2;
        }
        public void onReceive() {
            var self = player1.uid == GameApp.currentPlayer.uid ? player1 : player2;
            var enemy = player1.uid == GameApp.currentPlayer.uid ? player2 : player1;
            GameManager.Instance.initGame(self, enemy);
        }
    }
}
