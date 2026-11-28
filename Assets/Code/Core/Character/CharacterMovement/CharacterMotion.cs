using UnityEngine;

public sealed class CharacterMotion : IMotionProvider
{
    private readonly IHorizontalMoveConfig _configHorizontal;
    private readonly CharacterController _controller;

    public CharacterMotion(IMoveConfig config, CharacterController controller)
    {
        _configHorizontal = config.Horizontal;;
        _controller = controller;
    }

    public bool IsGrounded => _controller.isGrounded;

    public float GetSpeed()
    {
        return _configHorizontal.WalkSpeed;
    }

    public Vector3 GetDirection(Vector2 input)
    {
        Vector3 _verticalDirection = _controller.transform.forward * input.y;
        Vector3 _horizontalDirection = _controller.transform.right * input.x;

        Vector3 _desiredDirection = _verticalDirection + _horizontalDirection;
        return _desiredDirection;
    }
}
