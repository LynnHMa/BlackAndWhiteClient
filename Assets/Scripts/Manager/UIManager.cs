using Assets.Scripts.Network;
using Assets.Scripts.Network.Packet.Client;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : GameApp
{
    public static UIManager Instance { get; private set; }
    public GameObject UI_Menu;
    public GameObject UI_InGame;

    [Header("Menu")]
    public GameObject subUI_FindingPlayer;
    public GameObject subUI_ConnectingToServer;
    public TextMeshProUGUI ipText;
    public Button findPlayerButton;
    public TextMeshProUGUI currentNameText;
    public GameObject msgBox;
    public Action storedMsgBoxOKButtonAction;
    private bool findingPlayer;
    private void Awake()
    {
        Instance = this;
    }

    public async void onFindPlayerButtonClicked()
    {
        currentPlayer.playerName = currentNameText.text;
        if (!findingPlayer) await GameClient.sendPacketAsync(new ClientJoinFindingPlayerQueuePacket(currentPlayer));
        else
        {
            await GameClient.sendPacketAsync(new ClientLeaveFindingPlayerQueuePacket(currentPlayer.uid));
        }
    }
    public async void onConnectingToServerButtonClicked()
    {
        if(GameClient.client != null && GameClient.client.State == System.Net.WebSockets.WebSocketState.Open)
        {
            await GameClient.disconnectAsync();
        }
        await networkManager.connectToServer(ipText.text);
    }
    public void uiEventMatchMaking()
    {
        var findingPlayerButtonText = findPlayerButton.transform.GetChild(0)?.GetComponent<TextMeshProUGUI>();
        if (findingPlayerButtonText == null) return;

        findingPlayerButtonText.text = "Now Finding...";
        findingPlayer = true;
    }
    public void uiEventCancelMatchmaking()
    {
        var findingPlayerButtonText = findPlayerButton.transform.GetChild(0)?.GetComponent<TextMeshProUGUI>();
        if (findingPlayerButtonText == null) return;

        findingPlayerButtonText.text = "Find Player";
        findingPlayer = false;
    }
    public void uiEventGameStart()
    {
        UI_Menu.SetActive(false);
        UI_InGame.SetActive(true);
        var enemyText = UI_InGame.transform.Find("Your Enemy Text").GetComponent<TextMeshProUGUI>();
        enemyText.text = "Your Enemy: " + GameManager.enemy.playerName;
    }
    public void uiEventBackToMenu()
    {
        UI_Menu.SetActive(true);
        UI_InGame.SetActive(false);
    }
    public void openMsgBox(string msg,Action okButtonAction = null)
    {
        msgBox.SetActive(true);
        msgBox.transform.Find("msg").GetComponent<TextMeshProUGUI>().text = msg;
        storedMsgBoxOKButtonAction = okButtonAction;
    }
    public void closeMsgBox()
    {
        msgBox.SetActive(false);
        storedMsgBoxOKButtonAction?.Invoke();
        storedMsgBoxOKButtonAction = null;
    }
}
