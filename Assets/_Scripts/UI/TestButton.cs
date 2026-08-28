using UnityEngine;
using UnityEngine.UI;

public class TestButton : MonoBehaviour
{
    void Start()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener( () =>
        {
            SocketApiManager.Instance.SocketAuthService.ConnectAndSendSocketAuthRequest(
                PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Token,
                "Testgame123");

            SocketApiManager.Instance.SocketAuthService.OnSocketAuthSuccess += OnAuthSuccess;
        });
    }

    private void OnAuthSuccess()
    {
        SocketApiManager.Instance.SocketTestService.SendSyncTestRequest();
    }
}
