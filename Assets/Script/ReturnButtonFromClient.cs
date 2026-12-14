using UnityEngine;
using UnityEngine.UI;

public class ReturnButtonFromClient : MonoBehaviour
{
    [SerializeField] private Button buttonReturn;

    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject panelDisconnect;
    [SerializeField] private GameObject panelLobby;

    private void Start()
    {
        buttonReturn.onClick.AddListener(SetCanvas);
    }

    public void SetCanvas()
    {
        panelMainMenu.SetActive(true);
        panelDisconnect.SetActive(false);
        panelLobby.SetActive(false);
    }
    


}
