//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
public interface ICameraPresenter
{
    public void rotateCamera(float softTime);
    public void moveCamera(float softTime, Vector3 targetPosition);
    public void setTargetRotation(float minRotateX, float maxRotateX);
}
