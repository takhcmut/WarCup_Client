using UnityEngine;
using Newtonsoft.Json;

public class AuthInformationManager : MonoBehaviour
{
    public HttpAuthHttpResponse PlayerAuthInformation { get; private set; }
    
    void Start()
    {
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnLoginSuccess += OnLoginSuccess;
        }
    }
    
    void OnDestroy()
    {
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpAuthService.OnLoginSuccess -= OnLoginSuccess;
        }
    }
    
    public bool HasJwt()
    {
        return !string.IsNullOrEmpty(PlayerAuthInformation.Token);
    }

    public void ClearPlayerAuthInformation()
    {
        PlayerAuthInformation = null;
    }

    private void OnLoginSuccess(HttpAuthHttpResponse response)
    {
        string dataJson = JsonConvert.SerializeObject(response.Data);
        HttpAuthHttpResponse httpAuthHttpResponse = JsonConvert.DeserializeObject<HttpAuthHttpResponse>(dataJson);
        
        PlayerAuthInformation = httpAuthHttpResponse;
    }
}