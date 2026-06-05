//adress in unity : Assets > Scripts > Character> Service
using UnityEngine;
using Character.Models;

namespace Character.Services
{
    public class RotationService : IRotation
    {
        private RotationModel rotationModel;
        public RotationService(RotationModel rotationModel)
        {
            this.rotationModel = rotationModel;
        }
        public Quaternion rotate(Vector3 direction, float softTime)
        {
            rotationModel.targetRotation = Vector3.Lerp(rotationModel.targetRotation, direction, softTime * Time.deltaTime);
            return Quaternion.Euler(rotationModel.targetRotation);
        }

    }
}
