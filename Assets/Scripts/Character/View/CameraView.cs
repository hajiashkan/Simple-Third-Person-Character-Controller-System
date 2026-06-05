//adress in unity : Assets > Scripts > Character> View
using UnityEngine;

namespace Character.View
{
    public class CameraView : MonoBehaviour, ICameraView
    {
        #region Fields
        [SerializeField] private Transform Character;
        [SerializeField] private float rotationSoftTime;
        [SerializeField] private float movementSoftTime;
        [SerializeField] private float maxRotateX;
        [SerializeField] private float minRotateX;
        private ICameraPresenter cameraPresenter;
        #endregion
        #region RealTime
        public void Initialize(ICameraPresenter cameraPresenter)
        {
            this.cameraPresenter = cameraPresenter;
        }
        void Update()
        {
            if (cameraPresenter != null)
            {
                cameraPresenter.setTargetRotation(minRotateX, maxRotateX);
            }
        }
        void FixedUpdate()
        {
            if (cameraPresenter != null)
            {
                cameraPresenter.moveCamera(movementSoftTime, Character.position);
                cameraPresenter.rotateCamera(rotationSoftTime);
            }
        }
        #endregion
    }
}
