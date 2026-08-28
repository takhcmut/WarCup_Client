using UnityEngine;
using UnityEngine.UI;

public class EndGameUI : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    [SerializeField] private Button victoryContinueButton; 
    [SerializeField] private Button defeatContinueButton;  

    public void ShowVictory()
    {
        ShowInternal(true);
    }

    public void ShowDefeat()
    {
        ShowInternal(false);
    }

    private void ShowInternal(bool isVictory)
    {
        if (victoryPanel) victoryPanel.SetActive(isVictory);
        if (defeatPanel) defeatPanel.SetActive(!isVictory);

        gameObject.SetActive(true);

        if (victoryContinueButton)
        {
            victoryContinueButton.onClick.RemoveAllListeners();
            if (isVictory) victoryContinueButton.onClick.AddListener(OnClickContinue);
        }
        if (defeatContinueButton)
        {
            defeatContinueButton.onClick.RemoveAllListeners();
            if (!isVictory) defeatContinueButton.onClick.AddListener(OnClickContinue);
        }
    }

    private void OnClickContinue()
    {
        SocketApiManager.Instance.Disconnect();
        SceneEventManager.RequestSceneLoad("Homepage");
        PlayerInformationManager.Instance.InGameInformationManager.ClearPlayerInGameInformation();
    }
}
