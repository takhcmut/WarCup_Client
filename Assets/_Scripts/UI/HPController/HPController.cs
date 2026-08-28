using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HPController : MonoBehaviour
{
    [SerializeField] private Slider _HPBar;
    [SerializeField] private Image _fill;
    [SerializeField] private Image _delayFill;

    [SerializeField] private Color _delayFillColor;


    [SerializeField] private Gradient _HPGradient;
    [SerializeField] private float _delaySpeed = 1.0f;

    public bool IsDead => _currentHP <= 0;
    public float HPPercent => (float)_currentHP / _maxHP;


    private int _maxHP = -9999; // Default value indicating HP not set
    private int _currentHP;
    private float _maxFillWidth;

    public int maxHP => _maxHP;
    public int currentHP => _currentHP;


    private IEnumerator UpdateDelayFill(float from, float to)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * _delaySpeed;
            float value = Mathf.Lerp(from, to, t);
            _delayFill.rectTransform.sizeDelta = new Vector2(_maxFillWidth * value, _delayFill.rectTransform.sizeDelta.y);
            SetDelayFillColor(value);
            yield return null;
        }
        _delayFill.rectTransform.sizeDelta = new Vector2(_maxFillWidth * to, _delayFill.rectTransform.sizeDelta.y);
        SetDelayFillColor(to);
    }

    private IEnumerator UpdateHPHealing(float from, float to)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * _delaySpeed;
            float value = Mathf.Lerp(from, to, t);
            _HPBar.value = value * _maxHP;
            SetGradient();
            yield return null;
        }
        _HPBar.value = to * _maxHP;
        SetGradient();
    }

    private void SetGradient()
    {
        _fill.color = _HPGradient.Evaluate(_HPBar.normalizedValue);
    }

    private void SetDelayFillColor(float normalizedValue)
    {
        _delayFill.color = _delayFillColor;
    }

    public void SetMaxHP(int maxHP)
    {
        _maxHP = maxHP;
        _currentHP = _maxHP;
        _HPBar.maxValue = maxHP;
        _HPBar.value = maxHP;
        _maxFillWidth = _delayFill.rectTransform.sizeDelta.x;
        SetGradient();
        SetDelayFillColor(1f);
    }

    public void SetHP(int HP)
    {

        _currentHP = Mathf.Clamp(HP, 0, _maxHP);

        float currentNormalized = _HPBar.normalizedValue;
        float targetNormalized = (float)_currentHP / _maxHP;

        if (Mathf.Approximately(currentNormalized, targetNormalized)) return;


        StopAllCoroutines();

        if (targetNormalized < currentNormalized)
        {
            //Mất máu
            _HPBar.value = _currentHP;
            SetGradient();
            StartCoroutine(UpdateDelayFill(_delayFill.rectTransform.sizeDelta.x / _maxFillWidth, targetNormalized));
        }

        else
        {
            //Hồi máu
            _delayFill.rectTransform.sizeDelta = new Vector2(_maxFillWidth * targetNormalized, _delayFill.rectTransform.sizeDelta.y);
            SetDelayFillColor(targetNormalized);
            StartCoroutine(UpdateHPHealing(currentNormalized, targetNormalized));
        }

    }

    public void TakeDamage(int damage)
    {
        SetHP(_currentHP - damage);
    }
}
