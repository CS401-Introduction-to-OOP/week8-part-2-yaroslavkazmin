namespace Week8;
using System;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name){}

    public override void Close()
    {
        if (IsOpen)
        {
            IsOpen = false;
        }
    }

    public override void Open()
    {
        IsOpen = true;
    }

    public void Dispose()
    {
        Close();
    }
}