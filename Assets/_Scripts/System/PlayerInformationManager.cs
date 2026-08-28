using System.Collections.Generic;
using UnityEngine;

public class PlayerInformationManager : MonoBehaviour
{
    public static PlayerInformationManager Instance { get; private set; }
    public AuthInformationManager AuthInformationManager { get; private set; }
    public InGameInformationManager InGameInformationManager { get; private set; }
    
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

        InitializeManagers();
    }
    
    private void InitializeManagers()
    {
        AuthInformationManager = GetComponent<AuthInformationManager>();
        InGameInformationManager = GetComponent<InGameInformationManager>();
    }
}
