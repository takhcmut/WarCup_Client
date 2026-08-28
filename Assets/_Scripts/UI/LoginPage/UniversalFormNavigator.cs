using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UniversalFormNavigator : MonoBehaviour
{
    [Header("List element can TAB")]
    [SerializeField] private Selectable[] navigationOrder;

    [Header("Submit button")]
    [SerializeField] private Button submitButton;

    [Header("Highlight Outline")]
    [SerializeField] private bool useOutlineHighlight = true;

    private int currentIndex = 0;
    private bool keyboardNavActive = false;
    private bool justClicked = false;

    private void InitializeNavigation()
    {
        if (navigationOrder.Length == 0) return;
        EventSystem.current.SetSelectedGameObject(null);
        ClearAllHighlights();
        currentIndex = 0;
        keyboardNavActive = false;
        justClicked = true;
    }

    private void OnEnable()
    {
        InitializeNavigation();
    }

    private void Update()
    {
        if (navigationOrder.Length == 0) return;

        // 1. Mouse click
        if (HandleMouseInput())
            return;

        // 2. Cập nhật currentIndex theo selection
        UpdateCurrentIndex();

        // 3. Tab navigation
        HandleTabKey();

        // 4. Enter key
        HandleEnterKey();
    }

    private bool HandleMouseInput()
    {
        if (!Input.GetMouseButtonDown(0))
            return false;

        keyboardNavActive = false;
        ClearAllHighlights();
        EventSystem.current.SetSelectedGameObject(null);

        var sel = EventSystem.current.currentSelectedGameObject;
        if (sel != null)
        {
            var comp = sel.GetComponent<Selectable>();
            int idx = System.Array.IndexOf(navigationOrder, comp);
            if (idx >= 0)
                currentIndex = idx;
        }
        justClicked = true;
        return true;
    }

    private void UpdateCurrentIndex()
    {
        var selObj = EventSystem.current.currentSelectedGameObject;
        if (selObj != null)
        {
            var comp = selObj.GetComponent<Selectable>();
            int idx = System.Array.IndexOf(navigationOrder, comp);
            currentIndex = idx >= 0 ? idx : currentIndex;
        }
        else
        {
            currentIndex = 0;
        }
    }

    private void HandleTabKey()
    {
        if (!Input.GetKeyDown(KeyCode.Tab)) return;

        if (justClicked)
        {
            keyboardNavActive = true;
            SelectCurrent();
            justClicked = false;
        }
        else
        {
            keyboardNavActive = true;
            RemoveHighlight(currentIndex);
            currentIndex = (currentIndex + 1) % navigationOrder.Length;
            SelectCurrent();
        }
    }


    private void HandleEnterKey()
    {
        if (!Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter))
            return;

        var sel = EventSystem.current.currentSelectedGameObject;
        if (sel != null && sel.GetComponent<Button>() is Button btn && btn != submitButton)
        {
            btn.onClick.Invoke();
        }
        else
        {
            submitButton.onClick.Invoke();
        }
    }


    private void SelectCurrent()
    {
        var go = navigationOrder[currentIndex].gameObject;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(go);

        if (keyboardNavActive)
            AddHighlight(currentIndex);

        if (navigationOrder[currentIndex] is TMP_InputField input)
            input.ActivateInputField();
    }


    private void AddHighlight(int index)
    {
        if (!useOutlineHighlight)
        {
            return;
        }
        var outline = navigationOrder[index].GetComponent<Outline>();
        if (outline != null)
        {
            outline.enabled = true;
        }
    }

    private void RemoveHighlight(int index)
    {
        if (!useOutlineHighlight)
        {
            return;
        }
        var outline = navigationOrder[index].GetComponent<Outline>();
        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    private void ClearAllHighlights()
    {
        if (!useOutlineHighlight) return;
        foreach (var s in navigationOrder)
            if (s.GetComponent<Outline>() is Outline o)
                o.enabled = false;
    }

}
