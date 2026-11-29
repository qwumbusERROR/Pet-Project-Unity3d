using UnityEngine;

[CreateAssetMenu(fileName = "movementConfig", menuName = "Core/Character/Config/New Movement Config")]
public sealed class MovementConfig : ScriptableObject, IMoveConfig
{
    [SerializeField] private HorizontalMoveConfig _horizontal = new();
    public IHorizontalMoveConfig Horizontal => _horizontal;

    [SerializeField] private VerticalMoveConfig _vertical = new();
    public IVerticalMoveConfig Vertical => _vertical;

    [System.Serializable]
    public sealed class HorizontalMoveConfig : IHorizontalMoveConfig
    {
        [field: SerializeField, Min(0f)] public float WalkSpeed { get; private set; } = 6f;
    }

    [System.Serializable]
    public sealed class VerticalMoveConfig : IVerticalMoveConfig
    {
        [field: SerializeField, Range(-100f, 0f)] public float GravityScale { get; private set; } = -6f;
    }
}
