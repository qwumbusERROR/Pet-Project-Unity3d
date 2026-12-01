using System;
using UnityEngine;
using VContainer.Unity;

public abstract class ButtonReadInputBase : IStartable, IDisposable
{
    private readonly PlayerInputReader _reader;
    private bool _isPressed;

    public ButtonReadInputBase(PlayerInputReader reader)
    {
        _reader = reader;
    }

    protected abstract void Subscribe();
    protected abstract void Unsubscribe();

    public void Start() => Subscribe();
    public void Dispose() => Unsubscribe();
}
