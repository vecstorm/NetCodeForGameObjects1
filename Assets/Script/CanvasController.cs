using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasController : MonoBehaviour
{
    Canvas canvas;

    [SerializeField] private GameObject panelHostName;

    public void SetCanvasActive(GameObject canvas)
    {
        canvas.SetActive(true);

        if(panelHostName == canvas)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void SetCanvasInactive(GameObject canvas)
    {
        canvas.SetActive(false);

        if (panelHostName == canvas)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }


}
