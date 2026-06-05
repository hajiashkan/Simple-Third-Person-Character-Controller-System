//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
public interface IInputPresenter
{
    public bool isMoving();
    public Vector2 getMovementInputs();
    public float getActionInputs();
    public Vector2 getDirectionRotate();
}
