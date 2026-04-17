namespace Client.Frontend.Core;

public interface IFocusable
{
    void OnFocusGained();
    void OnFocusLost();
    void OnInput(UIInputAction action);
}

