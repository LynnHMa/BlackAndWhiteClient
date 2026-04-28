using Assets.Scripts.Network.Packet.Client;
using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(ClientJoinFindingPlayerQueuePacket), typeDiscriminator: "ClientJoinFindingPlayerQueuePacket")]
[JsonDerivedType(typeof(ClientPlayerTryToPutPiecePacket), typeDiscriminator: "ClientPlayerTryToPutPiecePacket")]
[JsonDerivedType(typeof(ClientGameoverPacket), typeDiscriminator: "ClientGameoverPacket")]
[JsonDerivedType(typeof(ClientLeaveFindingPlayerQueuePacket), typeDiscriminator: "ClientLeaveFindingPlayerQueuePacket")]
public interface IClientPacket : IPacket
{
}
