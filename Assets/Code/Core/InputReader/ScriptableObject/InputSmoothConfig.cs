using UnityEngine;
[CreateAssetMenu(fileName = "configInputSmooth", menuName = "Core/Input/Config/New Smooth Config")]
public sealed class InputSmoothConfig : ScriptableObject
{
    [Header("Move")]
    [SerializeField, Min(0f)] private float _directionRate = 10f;

    public float DirectionRate  => _directionRate;
}
