//adress in unity : Assets > Scripts > Character> Presenter
using System.Security.Cryptography.X509Certificates;
using Character.Models;
using UnityEngine;

namespace Character.Presenter
{
    public class MovementPresenter : IMovementPresenter
    {
        private CharacterController characterController;
        private ITransportaion transportaion;
        private IRotation rotation;
        private IInputsView inputsController;
        private IFilterRotation filterRotation;
        private Vector3 result;
        CameraModel cameraModel;
        private const float NULL_VALUE = 0;
        public MovementPresenter(CameraModel cameraModel, IInputsView inputsController, CharacterController characterController, ITransportaion transportaion, IRotation rotation, IFilterRotation filterRotation)
        {
            this.cameraModel = cameraModel;
            this.characterController = characterController;
            this.inputsController = inputsController;
            this.transportaion = transportaion;
            this.rotation = rotation;
            this.filterRotation = filterRotation;
        }
        public void moveCharacter(Transform characterTransform, float softTime, float runSpeed, float walkSpeed, float DIAGONAL_NORMALLIZER)
        {
            characterController.Move
            (
                transportaion.move
                (
                    getMovePint
                    (
                        characterTransform, runSpeed, walkSpeed, DIAGONAL_NORMALLIZER), softTime
                )
            );
        }
        public void rotateCharacter(Transform cameraTransform, float softTime)
        {
            if (inputsController.isMoving())
            {
                characterController.transform.rotation = rotation.rotate(filterRotation.getCameraDirection(cameraModel), softTime);
            }
        }
        private Vector3 getMovePint(Transform transform, float runSpeed, float walkSpeed, float diagonalNormallizer)
        {
            Vector3 result = getMoveDirection(inputsController.getMovementInputs(), diagonalNormallizer);
            result *= getMoveSpeed(inputsController.getActionInputs(), runSpeed, walkSpeed);
            return transform.TransformDirection(result);
        }
        private float getMoveSpeed(float action, float runSpeed, float walkSpeed)
        {
            if (action > NULL_VALUE)
            {
                return runSpeed;
            }
            return walkSpeed;
        }
        private Vector3 getMoveDirection(Vector2 direction, float diagonalNormalizer)
        {
            result.x = direction.x;
            result.z = direction.y;
            if (direction.x != NULL_VALUE && direction.y != NULL_VALUE)
            {
                result.x /= diagonalNormalizer;
                result.z /= diagonalNormalizer;
            }
            return result;
        }
    }
}
