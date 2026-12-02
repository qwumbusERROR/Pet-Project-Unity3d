using UnityEngine;

public readonly struct MoveInputData
{
    public readonly Vector2 Raw;
    public readonly float DeltaTime;

    public MoveInputData(Vector2 raw, float deltaTime)
    {
        Raw = raw;
        DeltaTime = deltaTime;
    }
}
