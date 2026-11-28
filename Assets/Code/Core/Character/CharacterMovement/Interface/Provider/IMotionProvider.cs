using UnityEngine;

public interface IMotionProvider
{
    public Vector3 GetDirection(Vector2 input);
    public float GetSpeed();
    public bool IsGrounded {get;}
}
