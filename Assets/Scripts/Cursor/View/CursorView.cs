//adress in unity : Assets > Scripts > Cursor> View
using UnityEngine;
public class CursorView : MonoBehaviour
{
    #region Fields
    [SerializeField] private bool ShowCursor;
    #endregion
    #region RealTime
    void Update()
    {
        SetCursor(ShowCursor);
    }
    #endregion
    #region Actions
    public void SetCursor(bool State)
    {
        CursorLockMode cursorLockMode = State ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.lockState = cursorLockMode;
        Cursor.visible = State;
    }
    #endregion
}
