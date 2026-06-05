//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
public interface IInputChecker
{
    public bool CheckInputs();
    public Vector2 getMovementInputs();
    public float getActionInputs();
    public Vector2 getDirectionRotate();
}
