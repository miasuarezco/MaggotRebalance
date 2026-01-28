using LabApi.Features.Wrappers;
using System;

public static class MaggotEvents
{
    public delegate void MaggotEventHandler<TEventArgs>(TEventArgs args) where TEventArgs : EventArgs;

    // The Event
    public static event MaggotEventHandler<TitanRoundEventArgs> OnTitanRoundStarted;

    // The Invoker
    public static void InvokeTitanRound(Player titan)
    {
        OnTitanRoundStarted?.Invoke(new TitanRoundEventArgs(titan));
    }

    public static event MaggotEventHandler<PagesRoundEventArgs> OnPagesRoundStarted;

    // The Invoker
    public static void InvokePagesRoundStart(Player slendy, Player eyes)
    {
        OnPagesRoundStarted?.Invoke(new PagesRoundEventArgs(slendy, eyes));
    }
}

public class TitanRoundEventArgs : EventArgs
{
    public Player Titan { get; }
    public TitanRoundEventArgs(Player titan) => Titan = titan;
}
public class PagesRoundEventArgs : EventArgs
{
    public Player Slendy { get; }
    public Player Eyes { get; }
    public uint PagesCollected { get; set; } = 0;
    public PagesRoundEventArgs(Player slendy, Player eyes)
    {
        Slendy = slendy;
        Eyes = eyes;
    }
}


