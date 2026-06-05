//adress in unity : Assets > Scripts > Character> View
using UnityEngine;

namespace Character.View
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterView : MonoBehaviour
    {
        #region Fields
        [Header("Movement Speeds")]
        [SerializeField][Range(0, 15)] private float walkSpeed = 5;
        [SerializeField][Range(0, 15)] private float runSpeed = 10;
        [SerializeField] private Transform characterCamera;

        [Header("Affecter")]
        [SerializeField] private float moveSoftTime = 7;
        [SerializeField] private float rotateSoftTime = 7;

        private IMovementPresenter movementPresenter;
        private const float DIAGONAL_NORMALLIZER = 2;
        #endregion
        #region RealTime
        public void Initialize(IMovementPresenter movementPresenter)
        {
            this.movementPresenter = movementPresenter;
        }
        private void FixedUpdate()
        {
            if (movementPresenter != null)
            {
                movementPresenter.rotateCharacter(characterCamera, rotateSoftTime);
                movementPresenter.moveCharacter(transform, moveSoftTime, runSpeed * Time.deltaTime, walkSpeed * Time.deltaTime, DIAGONAL_NORMALLIZER);
            }
        }
        #endregion
    }
}