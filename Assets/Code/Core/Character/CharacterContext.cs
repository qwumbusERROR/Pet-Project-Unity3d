using UnityEngine;

public interface IMoveProvider
{
    public IMoveReadInput Input {get;}
    public IMoveConfig Settings {get;}
    public IMotionProvider MotionProvider {get;}
}
