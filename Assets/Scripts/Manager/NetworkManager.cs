using System.Threading.Tasks;
using Assets.Scripts.Network;

public class NetworkManager : GameApp
{
    public static NetworkManager Instance { get;private set; }
    private void Awake()
    {
        Instance = this;
    }
    public async Task connectToServer(string ip)
    {
        var connectingResult = await GameClient.connectAsync(ip);
        print("ip:" + ip);
        if (connectingResult.Equals("SUCCESS"))
        {
            uiManager.openMsgBox("[Client] Connected to server! IP:" + ip);
            uiManager.subUI_ConnectingToServer.SetActive(false);
            uiManager.subUI_FindingPlayer.SetActive(true);
        }
        else
        {
            uiManager.openMsgBox("[Client] Connected to server failed: " + connectingResult);
        }
    }
    private async void OnApplicationQuit()
    {
        uiManager.closeMsgBox();
        await GameClient.disconnectAsync();
    }
}
