using UnityEngine;

public sealed class CharacterMotion
{
    private readonly IMoveConfig _moveConfig;
    private readonly IMoveReadInput _input;
    private readonly CharacterController _controller;

    public CharacterMotion(IMoveConfig config, IMoveReadInput input, CharacterController controller)
    {
        _moveConfig = config;
        _input = input;
        _controller = controller;
    }
    
}
