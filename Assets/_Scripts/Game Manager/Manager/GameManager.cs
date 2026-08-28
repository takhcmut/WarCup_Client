using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //Map
    [SerializeField] private PrefabLoader prefabLoader;
    
    private readonly Dictionary<string, GameObject> _objectDictionary = new Dictionary<string, GameObject>();
    
    [SerializeField] private PopupManager notificationPopupCanvas;
    
    //HP
    [SerializeField] private HPController playerHpBar;
    [SerializeField] private HPController enemyHpBar;
    
    //Map config
    private ExportGrid _gridData;
    public PositionConverter Converter { get; private set; }
    public bool[][] WalkableGrid { get; private set; }

    //Instance
    public static GameManager Instance { get; private set; }
    private HPManager _HPManager;
    
    public event Action OnLoadModelFinish;
    public event Action<GameObject> playerMinionSpawned;
    
    public bool IsOnCooldown { get; set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        LoadMapData();
    }
    
    private void LoadMapData()
    {
        string filePath = Path.Combine("Maps", SceneManager.GetActiveScene().name);
        TextAsset jsonFile = Resources.Load<TextAsset>(filePath);

        if (jsonFile == null)
        {
            Debug.LogError($"Không tìm thấy file map tại 'Resources/{filePath}'. Vui lòng kiểm tra lại đường dẫn và tên file.");
            return;
        }
        
        string jsonString = jsonFile.text;
        _gridData = JsonUtility.FromJson<ExportGrid>(jsonString);

        if (_gridData == null)
        {
            Debug.LogError("Phân tích JSON thất bại. Vui lòng kiểm tra cấu trúc file JSON có khớp với lớp ExportGrid không.");
            return;
        }

        Debug.Log($"Load map '{SceneManager.GetActiveScene().name}' thành công! Kích thước: {_gridData.width}x{_gridData.height}");
        Converter = new PositionConverter(_gridData);
        
        InitializeWalkableGrid();
        Debug.Log("GameManager đã sẵn sàng!");
    }
    
    private void InitializeWalkableGrid()
    {
        WalkableGrid = new bool[_gridData.height][];
        for (int row = 0; row < _gridData.height; row++)
        {
            WalkableGrid[row] = new bool[_gridData.width];
            for (int col = 0; col < _gridData.width; col++)
            {
                int index1D = row * _gridData.width + col;
                if (index1D < _gridData.data.Length)
                {
                    WalkableGrid[row][col] = _gridData.data[index1D] != 0;
                }
            }
        }
        Debug.Log("Walkable grid (2D) đã được tạo cho A*.");
    }

    void OnEnable()
    {
        _HPManager = GetComponent<HPManager>();
        
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess += OnLoadMapSuccess;
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapFailed += OnGameCrash;

            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeFailed += OnGameCrash;
            
            SocketApiManager.Instance.SocketMinionService.OnSpawningMinionSuccess += SpawnMinion;
            SocketApiManager.Instance.SocketMinionService.OnSpawningMinionFailed += OnGameCrash;

            SocketApiManager.Instance.SocketActionService.OnReceiveNormalAttackAnimationResponseFailed += OnGameCrash;
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastFailed += OnGameCrash;
            SocketApiManager.Instance.SocketActionService.OnSendSkillCastFailed += OnGameCrash;

            SocketApiManager.Instance.SocketIncomeService.OnSpawningResourceSuccess += SpawnResource;
        }
    }
    
    void OnDisable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess -= OnLoadMapSuccess;
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapFailed -= OnGameCrash;
            
            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeFailed -= OnGameCrash;
            
            SocketApiManager.Instance.SocketMinionService.OnSpawningMinionSuccess -= SpawnMinion;
            SocketApiManager.Instance.SocketMinionService.OnSpawningMinionFailed -= OnGameCrash;
            
            SocketApiManager.Instance.SocketActionService.OnReceiveNormalAttackAnimationResponseFailed -= OnGameCrash;
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastFailed -= OnGameCrash;
            SocketApiManager.Instance.SocketActionService.OnSendSkillCastFailed -= OnGameCrash;
            
            SocketApiManager.Instance.SocketIncomeService.OnSpawningResourceSuccess -= SpawnResource;
        }
    }
    
    private void OnLoadMapSuccess(SocketLoadMapResponse response)
    {
        foreach (var player in response.Players)
        {
            //SPAWN PLAYER
            GameObject champion = Instantiate(
                prefabLoader.SpawnChampion(player.Slot, 
                    player.ChampionType),
                new Vector3(player.XPosition, 0, player.ZPosition),
                Quaternion.Euler(0, player.YRotate, 0)
            );

            HPController hpBar;

            if (player.Slot == PlayerInformationManager.Instance.InGameInformationManager.PlayerSlot)
            {
                champion.tag = "Main Player";
                champion.AddComponent<PlayerController>();

                hpBar = Instantiate(playerHpBar, champion.transform);
                hpBar.GetComponentInChildren<TextMeshProUGUI>().text = player.Username;
                hpBar.transform.SetParent(champion.transform);

                if (_HPManager.PlayerHpController.maxHP == -9999)
                {
                    _HPManager.PlayerHpController.SetMaxHP(player.MaxHealth);   
                }
                
                if (_HPManager.BurgHPController.maxHP == -9999)
                {
                    _HPManager.BurgHPController.SetMaxHP(response.BurgHP);
                }
            }
            else
            {
                champion.tag = "Other Player";
                
                hpBar = Instantiate(enemyHpBar, champion.transform);
                hpBar.GetComponentInChildren<TextMeshProUGUI>().text = player.Username;
                hpBar.transform.SetParent(champion.transform);
            }
            
            IDController idController = champion.AddComponent<IDController>();
            idController.ID = player.ID;
            
            BoxCollider boxCollider = champion.AddComponent<BoxCollider>();
            boxCollider.center = new Vector3(0f, 1.75f, 0f);
            boxCollider.size = new Vector3(2f, 3.5f, 2f);
            
            champion.AddComponent<MovementController>();
            
            if (hpBar.maxHP == -9999)
            {
                hpBar.SetMaxHP(player.MaxHealth);
            }
            
            _objectDictionary.Add(player.ID, champion);
            
            //SPAWN TOWER
            foreach (var tower in player.Towers)
            {
                GameObject towerGameObject = Instantiate(
                    prefabLoader.SpawnTower(player.Slot),
                    new Vector3(tower.XTowerPosition, 0, tower.ZTowerPosition),
                    Quaternion.Euler(0, tower.YTowerRotate, 0)
                );

                if (player.Slot == PlayerInformationManager.Instance.InGameInformationManager.PlayerSlot)
                {
                    hpBar = Instantiate(playerHpBar, towerGameObject.transform);
                    hpBar.transform.SetParent(towerGameObject.transform);
                    towerGameObject.AddComponent<BuildingController>();
                }
                else
                {
                    hpBar = Instantiate(enemyHpBar, towerGameObject.transform);
                    hpBar.transform.SetParent(towerGameObject.transform);
                }

                towerGameObject.tag = "Building";
                
                IDController towerIDController = towerGameObject.AddComponent<IDController>();
                towerIDController.ID = tower.TowerID;
            
                BoxCollider towerBoxCollider = towerGameObject.AddComponent<BoxCollider>();
                towerBoxCollider.center = new Vector3(0f, 8f, 0f);
                towerBoxCollider.size = new Vector3(7f, 16.5f, 7f);
                
                if (hpBar.maxHP == -9999)
                {
                    hpBar.SetMaxHP(response.TowerHP);
                }
                
                hpBar.transform.localPosition = new Vector3(-1f, 7f, 0f);
                hpBar.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
                
                _objectDictionary.Add(tower.TowerID, towerGameObject);
            }
            
            
            //SPAWN BURG
            GameObject burgGameObject = Instantiate(
                prefabLoader.SpawnBurg(player.Slot),
                new Vector3(player.XBurgPosition, 0, player.ZBurgPosition),
                Quaternion.Euler(0, player.YBurgRotate, 0)
            );

            if (player.Slot == PlayerInformationManager.Instance.InGameInformationManager.PlayerSlot)
            {
                hpBar = Instantiate(playerHpBar, burgGameObject.transform);
                hpBar.transform.SetParent(burgGameObject.transform);
                burgGameObject.AddComponent<BuildingController>();
            }
            else
            {
                hpBar = Instantiate(enemyHpBar, burgGameObject.transform);
                hpBar.transform.SetParent(burgGameObject.transform);
            }
                
            burgGameObject.tag = "Building";
            
            IDController burgIDController = burgGameObject.AddComponent<IDController>();
            burgIDController.ID = player.BurgID;
            
            BoxCollider burgBoxCollider = burgGameObject.AddComponent<BoxCollider>();
            burgBoxCollider.center = new Vector3(0f, 6f, 0f);
            burgBoxCollider.size = new Vector3(14f, 12f, 13f);
                
            if (hpBar.maxHP == -9999)
            {
                hpBar.SetMaxHP(response.BurgHP);
            }
            
            hpBar.transform.localPosition = new Vector3(-0.5f, 4f, 0f);
            hpBar.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            
            _objectDictionary.Add(player.BurgID, burgGameObject);
        }
        
        OnLoadModelFinish?.Invoke();
    }

    private void OnGameCrash(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }

    public GameObject GetGameObject(string id)
    {
        return _objectDictionary[id];
    }
    
    private void SpawnMinion(SocketSpawningMinionResponse response) 
    {
        GameObject minion = Instantiate(
            prefabLoader.SpawnMinion(response.OwnerSlot, response.MinionType),
            new Vector3(response.XPosition, 0, response.ZPosition),
            Quaternion.Euler(0, response.YRotate, 0)
        );
        
        HPController hpBar;

        if (response.OwnerSlot ==
            PlayerInformationManager.Instance.InGameInformationManager.PlayerSlot)
        {
            minion.tag = "Main Player";
            
            hpBar = Instantiate(playerHpBar, minion.transform);
            hpBar.transform.SetParent(minion.transform);
            hpBar.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
            hpBar.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            minion.AddComponent<MinionController>();
            playerMinionSpawned?.Invoke(minion);
        }
        else
        {
            minion.tag = "Other Player";
            
            hpBar = Instantiate(enemyHpBar, minion.transform);
            hpBar.transform.SetParent(minion.transform);
            hpBar.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
            hpBar.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        }
        
        IDController idController = minion.AddComponent<IDController>();
        idController.ID = response.MinionID;
        
        BoxCollider boxCollider = minion.AddComponent<BoxCollider>();
        boxCollider.center = new Vector3(0f, 1.5f, 0f);
        boxCollider.size = new Vector3(2f, 3f, 2f);
        
        minion.AddComponent<MovementController>();
        
        if (hpBar.maxHP == -9999)
        {
            hpBar.SetMaxHP(response.MaxHealth);
        }
        
        _objectDictionary.Add(response.MinionID, minion);
        OnLoadModelFinish?.Invoke();
    }

    private void SpawnResource(SocketSpawningResourceResponse response)
    {
        GameObject prefab = prefabLoader.SpawnResource(response.IsSmallMine);

        GameObject resourcePrefab = Instantiate(
            prefab,
            new Vector3(response.XPosition, 0, response.ZPosition),
            prefab.transform.rotation
        );

        resourcePrefab.tag = "Resource";
        
        IDController idController = resourcePrefab.AddComponent<IDController>();
        idController.ID = response.ResourceID;
        
        BoxCollider boxCollider = resourcePrefab.AddComponent<BoxCollider>();
        boxCollider.center = new Vector3(0f, 0f, 0.0085f);
        boxCollider.size = new Vector3(0.015f, 0.015f, 0.015f);
        
        HPController hpBar = Instantiate(enemyHpBar, resourcePrefab.transform);
        hpBar.transform.SetParent(resourcePrefab.transform);
        hpBar.transform.localScale = new Vector3(0.0002f, 0.0002f, 0.0002f);

        if (response.IsSmallMine)
        {
            hpBar.transform.localPosition = new Vector3(0.0002f, -0.015f, 0.015f);   
        }
        else
        {
            hpBar.transform.localPosition = new Vector3(0.0002f, -0.016f, 0.016f);    
        }
        
        if (hpBar.maxHP == -9999)
        {
            hpBar.SetMaxHP(response.Health);
        }
        
        _objectDictionary.Add(response.ResourceID, resourcePrefab);
    }
}
