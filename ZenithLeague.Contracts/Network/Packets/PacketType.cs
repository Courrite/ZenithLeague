namespace ZenithLeague.Contracts.Network.Packets;

public enum PacketType
{
    // game
    StartRound = 0,
    FastState = 1,
    SlowState = 2,
    CreatePlayer = 3,

    // mm
    Queue = 100,
    Found = 101,
    
    // rooms
    RoomJoin = 200,
    RoomLeave = 201,
}