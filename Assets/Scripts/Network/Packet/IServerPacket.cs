
using Assets.Scripts.Network.Packet.Server;
using BlackAndWhiteServer.Network.Packet.Server;
using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ServerAddToFindingPlayerQueuePacket), typeDiscriminator: "ServerAddToFindingPlayerQueuePacket")]
[JsonDerivedType(typeof(ServerConnectSuccessPacket), typeDiscriminator: "ServerConnectSuccessPacket")]
[JsonDerivedType(typeof(ServerGameStartPacket), typeDiscriminator: "ServerGameStartPacket")]
[JsonDerivedType(typeof(ServerPlayerPutPiecePacket), typeDiscriminator: "ServerPlayerPutPiecePacket")]
[JsonDerivedType(typeof(ServerGameoverPacket), typeDiscriminator: "ServerGameoverPacket")]
[JsonDerivedType(typeof(ServerRemovedFromFindingPlayerQueue), typeDiscriminator: "ServerRemovedFromFindingPlayerQueue")]
public interface IServerPacket : IPacket
{
}
