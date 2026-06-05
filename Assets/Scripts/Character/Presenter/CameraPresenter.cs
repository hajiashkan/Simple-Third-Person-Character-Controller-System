//adress in unity : Assets > Scripts > Character> Presenter
using UnityEngine;
using Character.View;
using Character.Models;

namespace Character.Presenter
{
    public class CameraPresenter : ICameraPresenter
    {
        private ITransportaion transportaion;
        private IRotation rotation;
        private IFilterRotation filterRotation;
        private IInputsView inputsController;
        private Transform cameraTransform;
        private Vector3 CameraTargetRotation;
        private CameraModel cameraModel;

        public CameraPresenter(CameraModel cameraModel, IInputsView inputsController, Transform cameraTransform, ITransportaion transportaion, IRotation rotation, IFilterRotation filterRotation)
        {
            this.cameraModel = cameraModel;
            this.cameraTransform = cameraTransform;
            this.inputsController = inputsController;
            this.transportaion = transportaion;
            this.rotation = rotation;
            this.filterRotation = filterRotation;
        }
        public void rotateCamera(float softTime)
        {
            if (CameraTargetRotation == null) return;
            cameraTransform.rotation = rotation.rotate(CameraTargetRotation, softTime);
        }
        public void moveCamera(float softTime, Vector3 targetPosition)
        {
            cameraTransform.position = transportaion.move(targetPosition, softTime);
        }
        public void setTargetRotation(float minRotateX, float maxRotateX)
        {
            CameraTargetRotation = getCameraTargetRotation(minRotateX, maxRotateX);
        }

        private Vector3 getCameraTargetRotation(float minRotateX, float maxRotateX)
        {
            return filterRotation.getCameraTargetRotation(cameraModel, inputsController.getDirectionRotate(), minRotateX, maxRotateX);
        }
    }
}