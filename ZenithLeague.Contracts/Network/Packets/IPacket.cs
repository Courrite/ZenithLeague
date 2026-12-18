using System.Text.Json.Serialization;

namespace ZenithLeague.Contracts.Network.Packets;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(StartRound), (int)PacketType.StartRound)]
public interface IPacket
{   }