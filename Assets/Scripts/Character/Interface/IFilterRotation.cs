//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
using Character.Models;

public interface IFilterRotation
{
    public Vector3 getCameraDirection(CameraModel cameraModel);
    public Vector3 getCameraTargetRotation(CameraModel cameraModel, Vector2 inputDirectionRotate, float minRotateX, float maxRotateX);
}
