using System.Text.Json.Serialization;

namespace ZenithLeague.Contracts.Network.Packets;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(StartRound), (int)PacketType.StartRound)]
[JsonDerivedType(typeof(FastState), (int)PacketType.FastState)]
[JsonDerivedType(typeof(SlowState), (int)PacketType.SlowState)]
[JsonDerivedType(typeof(Linked), (int)PacketType.CreatePlayer)]
public interface IPacket
{   }