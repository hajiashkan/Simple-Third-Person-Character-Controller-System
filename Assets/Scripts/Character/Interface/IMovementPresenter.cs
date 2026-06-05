//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
public interface IMovementPresenter
{
    public void moveCharacter(Transform characterTransform, float softTime, float runSpeed, float walkSpeed, float DIAGONAL_NORMALLIZER);
    public void rotateCharacter(Transform cameraTransform, float softTime);
}
