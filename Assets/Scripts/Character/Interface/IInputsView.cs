
using UnityEngine;

public interface IInputsView
{
    public bool isMoving();
    public Vector2 getMovementInputs();
    public float getActionInputs();
    public Vector2 getDirectionRotate();
}
