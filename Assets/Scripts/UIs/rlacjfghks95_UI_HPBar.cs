using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class rlacjfghks95_UI_HPBar : MonoBehaviour
{
    private const float CellSpacing = 5f;

    [SerializeField] private rlacjfghks95_Combatant _combatant;
    [SerializeField] private bool _faceCamera = true;
    [SerializeField] private Color _cellColor = Color.green;

    private readonly List<Image> _hpCells = new();
    private RectTransform _rectTransform;
    private Image _cellTemplate;
    private int _currentHp = 1;
    private int _maxHp = 1;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindCombatant();
        if (_combatant == null)
            return;

        _combatant.HpChanged += SetHp;
        SetHp(_combatant.CurrentHp, _combatant.MaxHp);
    }

    private void OnDisable()
    {
        if (_combatant != null)
            _combatant.HpChanged -= SetHp;
    }

    private void LateUpdate()
    {
        if (!_faceCamera || Camera.main == null)
            return;

        transform.rotation = Camera.main.transform.rotation;
    }

    public void SetHp(int currentHp, int maxHp)
    {
        _maxHp = Mathf.Max(0, maxHp);
        _currentHp = Mathf.Clamp(currentHp, 0, _maxHp);

        CacheComponents();
        EnsureCellCount();
        LayoutCells();
        ApplyHpVisibility();
    }

    public void SetRatio(float ratio)
    {
        SetHp(Mathf.RoundToInt(Mathf.Clamp01(ratio) * _maxHp), _maxHp);
    }

    private void BindCombatant()
    {
        if (_combatant != null)
            return;

        _combatant = GetComponentInParent<rlacjfghks95_Combatant>();
        if (_combatant == null)
            Debug.LogError("[UI] UI_HPBar requires a parent Combatant.");
    }

    private void CacheComponents()
    {
        if (_cellTemplate != null)
            return;

        _rectTransform = transform as RectTransform;

        Image[] images = GetComponentsInChildren<Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].name != "HpCell")
                continue;

            _cellTemplate = images[i];
            _cellTemplate.color = _cellColor;
            _hpCells.Add(_cellTemplate);
            return;
        }

        Debug.LogError("[UI] UI_HPBar requires a child Image named HpCell.");
    }

    private void EnsureCellCount()
    {
        if (_cellTemplate == null)
            return;

        while (_hpCells.Count < _maxHp)
        {
            Image cell = Instantiate(_cellTemplate, _cellTemplate.transform.parent);
            cell.name = $"HpCell_{_hpCells.Count + 1}";
            cell.color = _cellColor;
            _hpCells.Add(cell);
        }

        for (int i = 0; i < _hpCells.Count; i++)
            _hpCells[i].gameObject.SetActive(i < _maxHp);
    }

    private void LayoutCells()
    {
        if (_maxHp <= 0)
            return;

        Vector2 size = _rectTransform.rect.size;
        float totalSpacing = CellSpacing * (_maxHp - 1);
        float cellWidth = (size.x - totalSpacing) / _maxHp;
        float startX = -size.x * 0.5f + cellWidth * 0.5f;

        for (int i = 0; i < _maxHp; i++)
        {
            RectTransform rectTransform = _hpCells[i].rectTransform;
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = new Vector2(startX + i * (cellWidth + CellSpacing), 0f);
            rectTransform.sizeDelta = new Vector2(cellWidth, size.y);
        }
    }

    private void ApplyHpVisibility()
    {
        for (int i = 0; i < _maxHp; i++)
            _hpCells[i].enabled = i < _currentHp;
    }

}
