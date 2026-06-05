//adress in unity : Assets > Scripts > Character> Service
using UnityEngine;
using Character.Models;

namespace Character.Services
{
    public class InputCheckerService : IInputChecker
    {
        private InputModel inputModel;
        public InputCheckerService(InputModel inputModel)
        {
            this.inputModel = inputModel;
        }

        //?
        public bool CheckInputs()
        {
            if (getMovementInputs() != Vector2.zero)
            {
                return true;
            }
            return false;
        }
        public Vector2 getMovementInputs()
        {
            return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        }
        public float getActionInputs()
        {
            return Input.GetAxis("Fire3");
        }
        public Vector2 getDirectionRotate()
        {
            inputModel.rotateDirection.y = Input.GetAxis("Mouse X");
            inputModel.rotateDirection.x = -Input.GetAxis("Mouse Y");
            return inputModel.rotateDirection;
        }
    }
}