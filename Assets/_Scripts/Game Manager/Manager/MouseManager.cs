using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class MouseManager : MonoBehaviour
{
    public static MouseManager Instance { get; private set; }
    [SerializeField] private LayerMask groundMask;

    // Event to notify when the right mouse button is clicked on the ground
    public event Action<Vector3> OnRightClick;
    public event Action<Vector3> OnLeftClick;
    public event Action<string> OnRayCastHit;


    [SerializeField] private GameObject clickEffectPrefab;

    // Select and Deselect 
    [SerializeField] private List<GameObject> playerMinionList = new List<GameObject>();

    [SerializeField] private List<GameObject> minionSelected = new List<GameObject>();

    Vector2 dragStartPosition = Vector2.zero;
    Vector2 dragEndPosition = Vector2.zero;

    [SerializeField] private Vector3 dragStartWorldPosition = Vector3.zero;
    [SerializeField] private Vector3 dragEndWorldPosition = Vector3.zero;
    private bool isDragging = false;
    [SerializeField] private RectTransform selectionBox;

    [SerializeField] private Canvas _UI_Canvas;

    [SerializeField] private GameObject attachedObject;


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
    }

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void OnEnable()
    {
        GameManager.Instance.playerMinionSpawned += AddPlayerMinion;
    }

    void OnDisable()
    {
        GameManager.Instance.playerMinionSpawned -= AddPlayerMinion;
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(1))
        {
            TryHandleRightClick();
        }
        if (Input.GetMouseButtonDown(0))
        {   
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                dragStartWorldPosition = hit.point;
                isDragging = true;
                selectionBox.gameObject.SetActive(true);
            }
            TryHandleLeftClick();            
        }
        if (Input.GetMouseButton(0) && isDragging)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundMask))
            {
                dragEndWorldPosition = hit.point;
                dragStartPosition = Camera.main.WorldToScreenPoint(dragStartWorldPosition);
                dragEndPosition = Camera.main.WorldToScreenPoint(dragEndWorldPosition);
                DrawSelectionBox(dragStartPosition, dragEndPosition);
            }
            
        }
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            selectionBox.gameObject.SetActive(false);
            dragStartPosition = Camera.main.WorldToScreenPoint(dragStartWorldPosition);
            dragEndPosition = Camera.main.WorldToScreenPoint(dragEndWorldPosition);
            DragSelectObjects(dragStartPosition, dragEndPosition);
        }
    }

    void TryHandleRightClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            GameObject hitObject = hit.collider.gameObject;

            if (((1 << hitObject.layer) & groundMask) != 0)
            {
                Vector3 effectPosition = hit.point + Vector3.up * 0.5f;
                Instantiate(clickEffectPrefab, effectPosition, Quaternion.identity);
                //Move minions
                if (minionSelected.Count > 0)
                {
                    List<string> minionIDs = new List<string>();
                    foreach (GameObject minion in minionSelected)
                    {
                        if (minion == null) continue; // Skip if the minion is null
                        minionIDs.Add(minion.GetComponent<IDController>().ID);
                    }
                    SocketMinionPositionRequest request = new SocketMinionPositionRequest
                    {
                        listMinionID = minionIDs,
                        X = hit.point.x,
                        Z = hit.point.z,
                        TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                    };
                    SocketApiManager.Instance.SocketPositionService.SendMinionPositionRequest(request);
                    ClearSelectedObjects();

                }
                // Move Player
                else OnRightClick?.Invoke(hit.point);

                if (attachedObject != null)
                {
                    attachedObject.transform.GetChild(0).gameObject.SetActive(false);
                    attachedObject = null;
                }

            }
            else
            {
                IDController idController = hitObject.GetComponent<IDController>();
                if (idController != null)
                {
                    if
                    (attachedObject != hitObject &&
                    hitObject.GetComponent<IDController>().ID != PlayerInformationManager.Instance.InGameInformationManager.PlayerID &&
                    !playerMinionList.Contains(hitObject) &&
                    !hitObject.GetComponent<MinionController>() &&
                    !hitObject.GetComponent<BuildingController>()
                    )
                    {
                        if (attachedObject != null) attachedObject.transform.GetChild(0).gameObject.SetActive(false);
                        attachedObject = hitObject;
                        hitObject.transform.GetChild(0).gameObject.SetActive(true);
                    }

                    if (minionSelected.Count > 0)
                    {
                        foreach (GameObject minion in minionSelected)
                        {   
                            if (minion == null) continue; // Skip if the minion is null
                            minion.GetComponent<MinionController>().SendAttachRequest(idController.ID);
                        }
                        ClearSelectedObjects();
                    }
                    else OnRayCastHit?.Invoke(idController.ID);
                }
            }
        }
    }

    public bool GetMouseWorldPosition(out Vector3 worldPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo))
        {
            worldPosition = hitInfo.point;
            return true;
        }

        worldPosition = Vector3.zero;
        return false;
    }

    // SELECT AND DESELECT OBJECTS
    void TryHandleLeftClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            GameObject hitObject = hit.collider.gameObject;
            if (((1 << hitObject.layer) & groundMask) != 0)
            {
                ClearSelectedObjects();
            }
            else
            {
                if (playerMinionList.Contains(hitObject) && hitObject.GetComponent<MinionController>())
                {
                    if (minionSelected.Contains(hitObject))
                    {
                        DeselectObject(hitObject);
                    }
                    else
                    {
                        minionSelected.Add(hitObject);
                        hitObject.transform.GetChild(1).gameObject.SetActive(true); // Turn on selected circle

                    }
                }

            }
        }
    }

    void DragSelectObjects(Vector3 start, Vector3 end)
    {
        Vector2 min = Vector2.Min(start, end);
        Vector2 max = Vector2.Max(start, end);

        foreach (GameObject minion in playerMinionList)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(minion.transform.position);
            if (screenPos.x > min.x && screenPos.x < max.x && screenPos.y > min.y && screenPos.y < max.y)
            {
                minionSelected.Add(minion);
                minion.transform.GetChild(1).gameObject.SetActive(true);
            }
        }
    }

    void DrawSelectionBox(Vector2 startScreen, Vector2 endScreen)
    {
        Vector2 localStart, localEnd;

        // Convert screen point to local UI point
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _UI_Canvas.transform as RectTransform,
            startScreen,
            _UI_Canvas.worldCamera,
            out localStart);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _UI_Canvas.transform as RectTransform,
            endScreen,
            _UI_Canvas.worldCamera,
            out localEnd);

        Vector2 boxStart = localStart;
        Vector2 boxEnd = localEnd;

        Vector2 boxCenter = (boxStart + boxEnd) / 2;
        Vector2 boxSize = new Vector2(Mathf.Abs(boxStart.x - boxEnd.x), Mathf.Abs(boxStart.y - boxEnd.y));

        selectionBox.localPosition = boxCenter;
        selectionBox.sizeDelta = boxSize;
    }

    void DeselectObject(GameObject obj)
    {
        for (int i = 0; i < minionSelected.Count; i++)
        {
            if (obj != null && minionSelected[i] == obj)
            {
                minionSelected[i].transform.GetChild(1).gameObject.SetActive(false); // Remove the selected circle
                break;
            }
        }
        minionSelected.Remove(obj);
    }

    void ClearSelectedObjects()
    {
        foreach (GameObject obj in minionSelected)
        {   
            if (obj == null) continue; // Skip if the minion is null
            if (obj.transform.childCount > 0)
            {
                obj.transform.GetChild(1).gameObject.SetActive(false); // Remove the selected circle
            }
        }
        minionSelected.Clear();
    }

    void AddPlayerMinion(GameObject minion)
    {
        playerMinionList.Add(minion);
    }
    
    public void removeMinionFromList(GameObject minion)
    {
        if (playerMinionList.Contains(minion))
        {
            playerMinionList.Remove(minion);
        }
        if (minionSelected.Contains(minion))
        {
            minionSelected.Remove(minion);
        }
    }

}
