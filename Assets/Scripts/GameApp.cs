
using UnityEngine;

public class GameApp : MonoBehaviour
{
    public static Player currentPlayer = new Player("EMPTY",666);
    public GameManager gameManager => GameManager.Instance;
    public PrefabManager prefabManager => PrefabManager.Instance;
    public HandManager handManager => HandManager.Instance;
    public UIManager uiManager => UIManager.Instance;
    public NetworkManager networkManager => NetworkManager.Instance;
}
