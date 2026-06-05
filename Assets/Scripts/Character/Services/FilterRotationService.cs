//adress in unity : Assets > Scripts > Character> Service
using UnityEngine;
using Character.Models;
namespace Character.Services
{
    public class FilterRotationService : IFilterRotation
    {
        private const float NULL_VALUE = 0;
        public Vector3 getCameraDirection(CameraModel cameraModel)
        {
            Vector3 FilteredResult = cameraModel.cameraTargetRotation;
            FilteredResult.x = FilteredResult.z = NULL_VALUE;
            return FilteredResult;
        }
        public Vector3 getCameraTargetRotation(CameraModel cameraModel, Vector2 inputDirectionRotate, float minRotateX, float maxRotateX)
        {
            cameraModel.cameraTargetRotation.x += inputDirectionRotate.x;
            cameraModel.cameraTargetRotation.x = cameraModel.cameraTargetRotation.x.KeepInLimitation(minRotateX, maxRotateX);
            cameraModel.cameraTargetRotation.y += inputDirectionRotate.y;
            cameraModel.cameraTargetRotation.z = NULL_VALUE;
            return cameraModel.cameraTargetRotation;
        }
    }
}