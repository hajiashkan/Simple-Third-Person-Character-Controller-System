//adress in unity : Assets > Scripts > Character> View
using UnityEngine;

namespace Character.View
{
    public class InputsView : MonoBehaviour, IInputsView
    {
        #region Fields
        private IInputPresenter inputPresenter;
        #endregion
        #region RealTime
        public void Initialize(IInputPresenter inputPresenter)
        {
            this.inputPresenter = inputPresenter;
        }
        #endregion
        #region Actions
        public bool isMoving()
        {
            if (inputPresenter == null) throw new NullValueExeption();
            return inputPresenter.isMoving();
        }
        public Vector2 getMovementInputs()
        {
            if (inputPresenter == null) throw new NullValueExeption();
            return inputPresenter.getMovementInputs();
        }
        public float getActionInputs()
        {
            if (inputPresenter == null) throw new NullValueExeption();
            return inputPresenter.getActionInputs();
        }
        public Vector2 getDirectionRotate()
        {
            if (inputPresenter == null) throw new NullValueExeption();
            return inputPresenter.getDirectionRotate();
        }
        #endregion
    }
}