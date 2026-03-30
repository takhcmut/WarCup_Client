using System;
using UnityEngine;
using UnityEngine.UI;

public class RoomVisibilityManager : MonoBehaviour
{
    [SerializeField] private Sprite visibleSprite;
    [SerializeField] private Sprite hiddenSprite;
    
    private bool _isVisible = true;
    private Image _visibilityImage;
    
    public bool IsVisible => _isVisible;

    private void Start()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnVisibilityClicked);
        
        _visibilityImage = transform.Find("VisibilityImage").GetComponent<Image>();;
    }

    void OnVisibilityClicked()
    {
        _isVisible = !_isVisible;

        if (_isVisible)
        {
            _visibilityImage.sprite = visibleSprite;
        }
        else
        {
            _visibilityImage.sprite = hiddenSprite;
        }
    }
}
