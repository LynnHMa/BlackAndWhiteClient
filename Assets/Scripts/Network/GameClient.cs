using System;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Assets.Scripts.Network
{
    public class GameClient
    {
        public static ClientWebSocket client { get; private set; }
        private static CancellationTokenSource cts;
        public static async Task<string> connectAsync(string ip)
        {
            client = new ClientWebSocket();
            cts = new CancellationTokenSource();
            try
            {
                var accurateIP = $"ws://{ip.Replace("\u200B", "").Trim()}/ws";
                UnityEngine.Debug.Log("[Client] Connecting to server : " + accurateIP);
                await client.ConnectAsync(new Uri(accurateIP), cts.Token);
                UnityEngine.Debug.Log("[Client] Successfully connected!!");
                _ = receiceLoop();
                return "SUCCESS";
            }
            catch(Exception ex)
            {
                UnityEngine.Debug.Log("[Client] Error connecting to server: " + ex.Message);
                return ex.Message;
            }
        }
        public static async Task sendPacketAsync(IClientPacket packet)
        {
            var ser = JsonSerializer.Serialize(packet);
            await sendMessageAsync(ser);
        }
        public static async Task disconnectAsync()
        {
            if(client != null)
            {
                cts.Cancel();
                await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Client disconnecting", CancellationToken.None);
                client.Dispose();
                UnityEngine.Debug.Log("[Client] Disconnected from the server!");
            }
        }
        private static async Task sendMessageAsync(string message)
        {
            if (client.State == WebSocketState.Open)
            {
                var bytes = Encoding.UTF8.GetBytes(message);
                await client.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, cts.Token);
            }
            else
            {
                UnityEngine.Debug.Log("[Client] Can't send message,because u didn't connect to the server!");
            }
        }
        private static async Task receiceLoop()
        {
            var buffer = new byte[1024 * 4];
            try
            {
                while (client.State == WebSocketState.Open)
                {
                    var result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), cts.Token);

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        UnityEngine.Debug.Log("[Client] Server closed!");
                        await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cts.Token);
                    }
                    else
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                        var options = new JsonSerializerOptions
                        {
                            IncludeFields = true,
                            PropertyNameCaseInsensitive = true
                        };
                        var packet = JsonSerializer.Deserialize<IServerPacket>(message, options);
                        if (packet != null)
                        {
                            packet.onReceive();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                UnityEngine.Debug.Log("[Client] Error receiving packet: " + ex.Message);
            }
        }
    }
}
