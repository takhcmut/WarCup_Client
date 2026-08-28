using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class HttpApiManager : MonoBehaviour
{
    public static HttpApiManager Instance { get; private set; }
    
    [SerializeField] private StaticURL httpBaseURL;
    
    //Services
    public HttpAuthService HttpAuthService { get; private set; }
    public HttpRoomService HttpRoomService { get; private set; }

    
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
        
        InitializeServices();
    }

    private void InitializeServices()
    {
        HttpAuthService = GetComponent<HttpAuthService>();
        HttpRoomService = GetComponent<HttpRoomService>();
    }

    public async Task SendHttpRequest<TRequest, TResponse>(
        string endpointSuffix, 
        string method,
        Action<TResponse> onSuccess, 
        Action<string> onFailure,
        TRequest requestData,
        bool requiresAuth)
    {
        string fullUrl = $"{httpBaseURL.URL}{endpointSuffix}";
        string json = requestData != null ? JsonConvert.SerializeObject(requestData) : null;
        
        using (UnityWebRequest webRequest = new UnityWebRequest(fullUrl, method))
        {
            if ((method == "POST" || method == "PUT") && json != null)
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
                webRequest.SetRequestHeader("Content-Type", "application/json");
            }
            webRequest.downloadHandler = new DownloadHandlerBuffer();
            
            if (requiresAuth)
            {
                if (PlayerInformationManager.Instance.AuthInformationManager.HasJwt())
                {
                    webRequest.SetRequestHeader("Authorization", "Bearer " + PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Token);
                }
                else
                {
                    string authError = "Authentication required but no JWT token found.";
                    onFailure?.Invoke(authError);
                    return;
                }
            }
            
            await webRequest.SendWebRequest();
            
            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                TResponse response = JsonConvert.DeserializeObject<TResponse>(webRequest.downloadHandler.text);
                onSuccess?.Invoke(response);
            }
            else
            {
                if (webRequest.downloadHandler?.text != null)
                {
                    HttpResponse error =  JsonConvert.DeserializeObject<HttpResponse>(webRequest.downloadHandler.text);
                    onFailure?.Invoke(error.Message);
                }
                else
                {
                    onFailure?.Invoke(webRequest.error);
                }
            }
        }
    }
}
