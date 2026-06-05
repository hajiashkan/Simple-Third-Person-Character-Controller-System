//adress in unity : Assets > Scripts > Character> Presenter
using System;
using UnityEngine;
namespace Character.Presenter
{
    public class InputPresenter : IInputPresenter
    {
        private IInputChecker inputChecker;
        public InputPresenter(IInputChecker inputChecker)
        {
            this.inputChecker = inputChecker;
        }
        public bool isMoving()
        {
            return inputChecker.getMovementInputs() == Vector2.zero ? false : true;
        }
        public Vector2 getMovementInputs()
        {
            return inputChecker.getMovementInputs();
        }
        public float getActionInputs()
        {
            return inputChecker.getActionInputs();
        }
        public Vector2 getDirectionRotate()
        {
            return inputChecker.getDirectionRotate();
        }
    }
}
