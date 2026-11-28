using UnityEngine;

[CreateAssetMenu(fileName = "movementConfig", menuName = "Core/Character/Config/New Movement Config")]
public class MovementConfig : ScriptableObject, IMoveConfig
{
    [SerializeField] private HorizontalMoveConfig _horizontal = new();
    public IHorizontalMoveConfig Horizontal => _horizontal;

    [System.Serializable]
    public class HorizontalMoveConfig : IHorizontalMoveConfig
    {
        [field: SerializeField, Min(0f)] public float WalkSpeed { get; private set; } = 6f;
    }
}
