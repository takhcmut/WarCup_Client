using UnityEngine;
using Newtonsoft.Json;

public class PlayerInformationManager : MonoBehaviour
{
    public static PlayerInformationManager Instance { get; private set; }
    
    public HttpAuthHttpResponse PlayerAuthInformation { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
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

    public void ClearPlayerInformation()
    {
        PlayerAuthInformation = null;
    }

    private void OnLoginSuccess(HttpAuthHttpResponse httpResponse)
    {
        string dataJson = JsonConvert.SerializeObject(httpResponse.Data);
        HttpAuthHttpResponse httpAuthHttpResponse = JsonConvert.DeserializeObject<HttpAuthHttpResponse>(dataJson);
        
        PlayerAuthInformation = httpAuthHttpResponse;
    }
}
