using System;
using System.Text.Json.Serialization;

[Serializable]
public class Player
{
    public string playerName { get; set; }
    public long uid { get; set; } = -1;
    public PlayerColor color { get; set; } = PlayerColor.None;
    [JsonConstructor]
    public Player(string playerName = "UNKNOWN", long uid = -1, PlayerColor color = PlayerColor.None)
    {
        this.playerName = playerName;
        this.uid = uid;
        this.color = color;
    }
}
public enum PlayerColor
{
    None,
    Black,
    White,
}
