#nullable enable

namespace ZenithLeague.Client.Frontend;

public abstract class BaseGui : Monocle.Entity
{
    public string Name = "BaseGui";
    public string[] Attributes = [];

    public BaseGui()
    {
        Collidable = false;
    }
}