using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class CursorUIManager : MonoBehaviour
{
    public static CursorUIManager Instance { get; private set; }

    [Header("UI Cursor")]
    [SerializeField] private Image cursorImage;

    [Header("Cursor Sprites")]
    [SerializeField] private Sprite defaultCursor;
    [SerializeField] private Sprite hoverCursor;
    [SerializeField] private Sprite clickCursor;
    [SerializeField] private Sprite loadingCursor;

    private Dictionary<CursorType, Sprite> cursorMap;
    private CursorType currentType = CursorType.Default;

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
            return;
        }

        Cursor.SetCursor(null, Vector2.zero, CursorMode.ForceSoftware);
        Cursor.visible = false;

        cursorMap = new Dictionary<CursorType, Sprite>()
        {
            { CursorType.Default, defaultCursor },
            { CursorType.Hover, hoverCursor },
            { CursorType.Click, clickCursor },
            { CursorType.Loading, loadingCursor }
        };
    }


    private void Update()
    {
        // Di chuyển chuột UI theo vị trí thật
        if (cursorImage != null)
            cursorImage.transform.position = Input.mousePosition;

        // Click đổi tạm thời
        if (Input.GetMouseButtonDown(0))
            SetCursor(CursorType.Click);
        else if (Input.GetMouseButtonUp(0) && currentType == CursorType.Click)
            SetCursor(CursorType.Default);
    }

    public void SetCursor(CursorType type)
    {
        if (cursorMap.ContainsKey(type) && type != currentType)
        {
            cursorImage.sprite = cursorMap[type];
            currentType = type;
        }
    }

    public void ResetToDefault() => SetCursor(CursorType.Default);
}
